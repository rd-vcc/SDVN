using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.ViewModel
{
    public class KeyenceCommand
    {
        private string _model;
        private string _error;
        private string CR = "\r";
        private string LF = "\n";
        private string SP = " ";

        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        public string Error
        {
            get { return _error; }
            set { _error = value; }
        }
        public string ModelReponse(string model)
        {

            switch (model)
            {
                case "57\r\n":
                    return "KV-8000";

                case "55\r\n":
                    return "KV-7500";

                case "54\r\n":
                    return "KV-7300";

                case "53\r\n":
                    return "KV-5500";


                case "52\r\n":
                    return "KV-5000";


                case "51\r\n":
                    return "KV-3000";

                case "128\r\n":
                    return "KV-NC32T";
                default:
                    return "No Device";

            }
        }

        public string ErrorResponse()
        {
            switch (Error)
            {
                case "010\r\n":
                    return "SBN Exceeds Nesting limit";
                case "011\r\n":
                    return "FOR-NEXT Exceeds Nesting Limit";
                case "015\r\n":
                    return "Failed to convert";
                case "022\r\n":
                    return "Macro Exceeds Nesting Limit";
                case "027\r\n":
                    return "Invalid Object";
                case "029\r\n":
                    return "Ladder Stack Error";
                case "030\r\n":
                    return "Scan Time Over";
                case "031\r\n":
                    return "Ladder Stack Oveflow";
                case "040\r\n":
                    return "No Ladder Program";
                case "050\r\n":
                    return "Unit Info Checksum Error";
                case "051\r\n":
                    return "No Unit Info Set";
                case "052\r\n":
                    return "No Unit Connected";
                case "053\r\n":
                    return "Unit Timeout";
                case "054\r\n":
                    return "Number of Units Mismatch";
                case "055\r\n":
                    return "Unit Type Mismatch";
                case "056\r\n":
                    return "Expansion Bus Comm Error";
                case "057\r\n":
                    return "No End Unit";
                case "059\r\n":
                    return "Unit Version Error";
                case "063\r\n":
                    return "Power Restoring Needed ";
                case "080\r\n":
                    return "Flash ROM Failure";
                case "083\r\n":
                    return "Battery Voltage Degradation";
                case "085\r\n":
                    return "Clock Data Lost";
                case "086\r\n":
                    return "RTC Failure";
                case "087\r\n":
                    return "Memory Card Failure";
                case "088\r\n":
                    return "Memory Card Removed";
                case "089\r\n":
                    return "During Storage Access Power OFF";
                case "090\r\n":
                    return "Waiting Storage Access";
                case "095\r\n":
                    return "File Access Busy";
                case "102\r\n":
                    return "Power OFF Error";
                case "103\r\n":
                    return "Shutdown Timeout";
                case "106\r\n":
                    return "Abnormal Reset";
                case "107\r\n":
                    return "System Error";
                case "108\r\n":
                    return "Convert warning";
                default:
                    return "Error";

            }
        }

        public string MnChangeMode()
        {
            return "M" + CR;
        }


        public string ERClearError()
        {
            return "ER" + CR + LF;
        }

        public string QueryModelP()
        {
            return "?K" + CR;
        }

        public string ConfirmOperatingMode()
        {
            return "?M" + CR;
        }
        public string ForcedSetST(string deviceType, string deviceNo)
        {
            return "ST " + $"{deviceType}" + $"{deviceNo}" + CR;
        }
        public string ForceForcedReset(string deviceType, string deviceNo)
        {
            return "RS " + $"{deviceType}" + $"{deviceNo}" + CR;
        }

        public string ReadDataOneData(string DeviceType, string DeViceNo, string DataFormat)
        {
            return "RD " + $"{DeviceType}" + $"{DeViceNo}" + $"{DataFormat}" + CR;
        }

        public string ReadDeviceDataSpecial(string DeviceType, string DeviceNo, string DataFormat, int NumberOfReadData)
        {
            return "RDS " + SP + DeviceType + DeviceNo + DataFormat + SP + Convert.ToString(NumberOfReadData) + CR;
        }

        //
        public string WriteDataOne(string DeviceType, string DeviceNo, string DataFormat, string Data)
        {
            return "WR" + SP + DeviceType + DeviceNo + DataFormat + SP + Data + CR;
        }

        public string WriteDataConsecutive(string DeviceType, string DeviceNo, string DataFormat, string Data, int DataNumber)
        {
            switch (DataNumber)
            {
                case 1:
                    return "WRS" + DeviceType + DeviceNo + DataFormat + Convert.ToString(DataNumber) + Data + CR;

                case 2:
                    return "WRS" + SP + DeviceType + DeviceNo + DataFormat + SP + Convert.ToString(DataNumber) + SP + Data.Split(' ')[0] + SP + Data.Split(' ')[1] + CR;

                case 3:
                    return "WRS" + SP + DeviceType + DeviceNo + DataFormat + SP + Convert.ToString(DataNumber) + SP + Data.Split(' ')[0] + SP + Data.Split(' ')[1] + SP + Data.Split(' ')[2] + CR;

                case 4:
                    return "WRS" + SP + DeviceType + DeviceNo + DataFormat + SP + Convert.ToString(DataNumber) + SP + Data.Split(' ')[0] + SP + Data.Split(' ')[1] + SP + Data.Split(' ')[2] + SP + Data.Split(' ')[3] + CR;

                case 5:
                    return "WRS" + SP + DeviceType + DeviceNo + DataFormat + SP + Convert.ToString(DataNumber) + SP + Data.Split(' ')[0] + SP + Data.Split(' ')[1] + SP + Data.Split(' ')[2] + SP + Data.Split(' ')[3] + SP + Data.Split(' ')[4] + CR;

                default:
                    return "WRS" + DeviceType + DeviceNo + DataFormat + Convert.ToString(DataNumber) + Data + CR; ;
            }

        }
        //Decode thanh ghi sang chuỗi
        public string DecodeRegisters(string dataString)
        {
            // Chuyển chuỗi dữ liệu thành mảng số nguyên
            dataString = dataString.Trim();
            string[] parts = dataString.Split(' ');
            ushort[] registers = Array.ConvertAll(parts, ushort.Parse);

            // Chuyển đổi sang chuỗi ASCII
            StringBuilder result = new StringBuilder();
            foreach (ushort register in registers)
            {
                // Lấy byte cao và thấp
                char highByte = (char)(register >> 8);
                char lowByte = (char)(register & 0xFF);

                // Thêm byte cao và thấp vào chuỗi (nếu không phải NULL)
                if (highByte != '\0') result.Append(highByte);
                if (lowByte != '\0') result.Append(lowByte);
            }
            Console.WriteLine(result.ToString());
            return result.ToString();
        }

        //Convert sang 32bit float
        public float ConvertToFloat(string dataString, bool bigEndian = true)
        {
            // Tách chuỗi thành mảng số
            string[] parts = dataString.Trim().Split(' ');
            if (parts.Length != 2)
                throw new ArgumentException("Dữ liệu phải có đúng 2 thanh ghi (32-bit float)");

            // Chuyển chuỗi thành số nguyên (ushort)
            ushort highRegister = ushort.Parse(parts[0]);
            ushort lowRegister = ushort.Parse(parts[1]);

            uint rawValue = bigEndian
            ? ((uint)lowRegister << 16) | highRegister  
            : ((uint)highRegister << 16) | lowRegister; 
            // Chuyển đổi từ uint sang float
            return BitConverter.ToSingle(BitConverter.GetBytes(rawValue), 0);
        }
        public List<float> ConvertToFloatList(string dataString, int registerCount, bool bigEndian = true)
        {
            // Tách chuỗi thành mảng số
            string[] parts = dataString.Trim().Split(' ');

            if (parts.Length != registerCount || registerCount % 2 != 0)
                throw new ArgumentException("Số thanh ghi phải là bội số của 2 và đúng với dữ liệu.");

            List<float> floatList = new List<float>();

            for (int i = 0; i < parts.Length; i += 2)
            {
                // Chuyển từng cặp thanh ghi thành ushort
                ushort highRegister = ushort.Parse(parts[i]);
                ushort lowRegister = ushort.Parse(parts[i + 1]);

                // Ghép thành số 32-bit (Big-endian: High trước, Low sau)
                uint rawValue = bigEndian
                    ? ((uint)lowRegister << 16) | highRegister  
                    : ((uint)highRegister << 16) | lowRegister; 

                // Chuyển đổi từ uint sang float
                float floatValue = BitConverter.ToSingle(BitConverter.GetBytes(rawValue), 0);

                // Thêm vào danh sách
                floatList.Add(floatValue);
            }

            return floatList;
        }

        //Convert sang int 32bit
        public int ConvertToInt(string dataString, bool bigEndian = true)
        {
            // Tách chuỗi thành mảng số
            string[] parts = dataString.Trim().Split(' ');
            if (parts.Length != 2)
                throw new ArgumentException("Dữ liệu phải có đúng 2 thanh ghi (32-bit int)");

            // Chuyển chuỗi thành số nguyên (ushort)
            ushort highRegister = ushort.Parse(parts[0]);
            ushort lowRegister = ushort.Parse(parts[1]);

            // Ghép thành số 32-bit (Big-endian: High trước, Low sau)
            int rawValue = bigEndian
                ? ((int)lowRegister << 16) | highRegister  
                : ((int)highRegister << 16) | lowRegister; 

            return rawValue;
        }
        public List<int> ConvertToIntList(string dataString, int registerCount, bool bigEndian = true)
        {
            // Tách chuỗi thành mảng số
            string[] parts = dataString.Trim().Split(' ');

            if (parts.Length != registerCount || registerCount % 2 != 0)
                throw new ArgumentException("Số thanh ghi phải là bội số của 2 và đúng với dữ liệu.");

            List<int> intList = new List<int>();

            for (int i = 0; i < parts.Length; i += 2)
            {
                // Chuyển từng cặp thanh ghi thành số nguyên 32-bit
                ushort highRegister = ushort.Parse(parts[i]);
                ushort lowRegister = ushort.Parse(parts[i + 1]);

                int rawValue = bigEndian
                    ? ((int)lowRegister << 16) | highRegister  // ✅ Đảo ngược thứ tự
                    : ((int)highRegister << 16) | lowRegister; // ❌ Cách cũ (Sai)

                intList.Add(rawValue);
            }

            return intList;
        }


        //Convert to 16bit binary
        public string ConvertSingleRegisterToBinary(string dataString)
        {
            // Chuyển chuỗi thành số nguyên (ushort)
            ushort value = ushort.Parse(dataString);

            // Chuyển sang binary 16-bit (đủ 16 số 0/1)
            return Convert.ToString(value, 2).PadLeft(16, '0');
        }

        // ✅ Hàm chuyển nhiều thanh ghi 16-bit sang danh sách binary
        public List<string> ConvertMultipleRegistersToBinary(string dataString)
        {
            // Tách chuỗi thành mảng số
            string[] parts = dataString.Trim().Split(' ');

            List<string> binaryList = new List<string>();

            foreach (string part in parts)
            {
                // Chuyển từng số sang binary và thêm vào danh sách
                binaryList.Add(ConvertSingleRegisterToBinary(part));
            }

            return binaryList;
        }
        public List<string> ConvertRegistersToBinaryString(string dataString)
        {
            // Tách chuỗi thành mảng số
            string[] parts = dataString.Trim().Split(' ');

            List<string> binaryList = new List<string>();

            foreach (string part in parts)
            {
                // Chuyển từng số sang binary và thêm vào danh sách
                //foreach(string item in part) 
                //{ 

                //}
                binaryList.Add(ConvertSingleRegisterToBinary(part));
            }

            return binaryList;
        }
        public KeyenceCommand()
        {

        }
        ~KeyenceCommand()
        {

        }
    }
}
