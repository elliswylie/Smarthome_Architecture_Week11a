using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filepath;

        public string FilePath
        {
            get {  return filepath; }
            set { filepath = value; }
        }

        public DeviceStorage(string csv_filepath)
        {
            this.FilePath = csv_filepath;
        }

        public bool FileExists()
        {
            return File.Exists(FilePath);
        }

        public void Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(FilePath);

            foreach (string line in lines)
            {
                devices.Add(FromCSV(line));
            }
        }

        private SmartDevice FromCSV(string line)
        {
            string[] parts = line.Split(',');

            string type = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool on = bool.Parse(parts[3]);

            switch (type)
            {
                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, on);
                case "Speaker":
                    int volume = int.Parse(parts[4]);
                    bool isPlaying = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, isPlaying, id, name, on);
                case "Camera":
                    string resolution = parts[4];
                    bool recordingStatus = bool.Parse(parts[5]);
                    return new SmartSecurityCamera(id, name, on, resolution, recordingStatus);
                case "Thermostat":
                    double currentTemp = double.Parse(parts[4]);
                    double targetTemp = double.Parse(parts[5]);
                    return new SmartThermostat(currentTemp, targetTemp, id, name, on);
                default:
                    throw new ArgumentException($"Unknown device type: {type}"); 
            }
        }




    }
}
