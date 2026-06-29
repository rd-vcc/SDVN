using System;
using System.Collections.Concurrent;
using MySql.Data.MySqlClient;

public class ErrorEventCoordinator
{
    private readonly string _connectionString;

    // snapshot 32-bit gần nhất cho mỗi (machineId:dmBase)
    private readonly ConcurrentDictionary<string, uint> _lastMask =
        new ConcurrentDictionary<string, uint>();

    // pending từ server (ON/OFF) chờ snapshot client
    private readonly ConcurrentDictionary<string, Tuple<bool, DateTime>> _pending =
        new ConcurrentDictionary<string, Tuple<bool, DateTime>>();

    public ErrorEventCoordinator(string connectionString)
    {
        _connectionString = connectionString;
    }

    // SERVER gọi: payload "301DM12345ON" hoặc "301DM12345OFF"
    public void OnServerSignal(string payload)
    {
        int machineId, dmBase;
        bool isOn;
        if (!TryParse(payload, out machineId, out dmBase, out isOn))
            return;

        string key = MakeKey(machineId, dmBase);

        uint mask;
        if (_lastMask.TryGetValue(key, out mask))
        {
            ApplyMask(machineId, dmBase, isOn, mask);
        }
        else
        {
            _pending[key] = new Tuple<bool, DateTime>(isOn, DateTime.Now);
        }
    }

    // CLIENT gọi: khi hostlink trả về 2 word (DMbase, DMbase+1)
    public void OnClientSnapshot(int machineId, int dmBase, ushort lowWord, ushort highWord)
    {
        string key = MakeKey(machineId, dmBase);
        uint mask = ((uint)highWord << 16) | (uint)lowWord;

        _lastMask[key] = mask;

        Tuple<bool, DateTime> pend;
        if (_pending.TryRemove(key, out pend))
        {
            ApplyMask(machineId, dmBase, pend.Item1, mask);
        }
        // nếu không có pending thì thôi (bạn vẫn có snapshot để lần sau dùng)
    }

    // Áp dụng: ON -> mở event cho bit=1; OFF -> đóng event cho bit=0
    private void ApplyMask(int machineId, int dmBase, bool isOn, uint mask32)
    {
        using (var conn = new MySqlConnection(_connectionString))
        {
            conn.Open();

            for (int bit = 0; bit < 32; bit++)
            {
                bool bitIsOn = ((mask32 >> bit) & 1u) == 1u;
                if (isOn && bitIsOn)
                {
                    TryOpenEvent(conn, machineId, dmBase, bit);
                }
                else if (!isOn && !bitIsOn)
                {
                    TryCloseEvent(conn, machineId, dmBase, bit);
                }
            }
        }
    }

    // --------- DB helpers ---------

    // Nếu bạn đang lưu ErrorCode là số (0..31), đổi ecode = bitIndex.ToString();
    private int GetErrorTypeId(MySqlConnection conn, int machineId, int dmBase, int bitIndex)
    {
        const string sql = @"SELECT ErrorTypeID FROM errortype 
                             WHERE MachineID=@mid AND ErrorCode=@ecode
                             LIMIT 1";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            // DÒNG DƯỚI: map format "DM{base}:{bit}" (khuyến nghị nếu một máy có nhiều cụm DM)
            string ecode = "DM" + dmBase.ToString() + ":" + bitIndex.ToString();

            // NẾU dùng chỉ số bit thuần (0..31) thì thay:
            // string ecode = bitIndex.ToString();

            cmd.Parameters.AddWithValue("@mid", machineId);
            cmd.Parameters.AddWithValue("@ecode", ecode);
            object obj = cmd.ExecuteScalar();
            return (obj == null || obj == DBNull.Value) ? -1 : Convert.ToInt32(obj);
        }
    }

    private void TryOpenEvent(MySqlConnection conn, int machineId, int dmBase, int bitIndex)
    {
        int etid = GetErrorTypeId(conn, machineId, dmBase, bitIndex);
        if (etid <= 0) return;

        const string sql = @"
            INSERT INTO errorevent (MachineID, ErrorTypeID, StartTime)
            SELECT @mid, @etid, NOW()
            FROM DUAL
            WHERE NOT EXISTS (
                SELECT 1 FROM errorevent 
                WHERE MachineID=@mid AND ErrorTypeID=@etid AND EndTime IS NULL
            );";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@mid", machineId);
            cmd.Parameters.AddWithValue("@etid", etid);
            cmd.ExecuteNonQuery();
        }
    }

    private void TryCloseEvent(MySqlConnection conn, int machineId, int dmBase, int bitIndex)
    {
        int etid = GetErrorTypeId(conn, machineId, dmBase, bitIndex);
        if (etid <= 0) return;

        const string sql = @"
            UPDATE errorevent 
            SET EndTime = NOW()
            WHERE MachineID=@mid AND ErrorTypeID=@etid AND EndTime IS NULL
            ORDER BY StartTime DESC
            LIMIT 1;";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@mid", machineId);
            cmd.Parameters.AddWithValue("@etid", etid);
            cmd.ExecuteNonQuery();
        }
    }

    // --------- Utils ---------
    private static string MakeKey(int machineId, int dmBase)
    {
        return machineId.ToString() + ":" + dmBase.ToString();
    }

    private static bool TryParse(string payload, out int machineId, out int dmBase, out bool isOn)
    {
        machineId = 0; dmBase = 0; isOn = false;
        if (string.IsNullOrEmpty(payload)) return false;

        // trạng thái
        if (payload.EndsWith("ON", StringComparison.OrdinalIgnoreCase))
        {
            isOn = true;
            payload = payload.Substring(0, payload.Length - 2);
        }
        else if (payload.EndsWith("OFF", StringComparison.OrdinalIgnoreCase))
        {
            isOn = false;
            payload = payload.Substring(0, payload.Length - 3);
        }
        else
        {
            return false;
        }

        // tách "DM"
        int at = payload.IndexOf("DM", StringComparison.OrdinalIgnoreCase);
        if (at <= 0) return false;

        string midStr = payload.Substring(0, at);
        if (!int.TryParse(midStr, out machineId)) return false;

        string dmStr = payload.Substring(at + 2);
        if (!int.TryParse(dmStr, out dmBase)) return false;

        return true;
    }
}
