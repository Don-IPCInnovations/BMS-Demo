using System;
using System.Collections.Generic;
using System.IO.BACnet;

public class BacnetService
{
    private BacnetClient client;
    private BacnetAddress deviceAddress;
    private uint deviceId;
    private string DDCIP = "192.168.10.50";

    public event Action<float, float> OnSensorUpdate;
    
    public void Start()
    {
        client = new BacnetClient(new BacnetIpUdpProtocolTransport(47808, false, false, 1472, DDCIP));

        client.OnIam += Client_OnIam;
        client.Start();

        client.WhoIs();
    }
    public void Stop()
    {
        try
        {
            if (client != null)
            {
                client.OnIam -= Client_OnIam;
                client.Dispose();
                client = null;
            }

            deviceAddress = null;
            deviceId = 0;
        }
        catch
        {
            // swallow exceptions on shutdown
            // HMIs should fail quietly here
        }
    }

    private void Client_OnIam(
        BacnetClient sender,
        BacnetAddress address,
        uint deviceId,
        uint maxApdu,
        BacnetSegmentations segmentation,
        ushort vendorId)
    {
        this.deviceAddress = address;
        this.deviceId = deviceId;
    }

    public void ReadSensors()
    {
        if (deviceAddress == null) return;

        float temperature = ReadAnalogValue(1); // AI-1
        float humidity = ReadAnalogValue(2)/100; // AI-2

        OnSensorUpdate?.Invoke(temperature, humidity);
    }

    private float ReadAnalogValue(uint instance)
    {
        IList<BacnetValue> values;

        client.ReadPropertyRequest(
            deviceAddress,
            new BacnetObjectId(BacnetObjectTypes.OBJECT_ANALOG_INPUT, instance),
            BacnetPropertyIds.PROP_PRESENT_VALUE,
            out values
        );

        return Convert.ToSingle(values[0].Value);
    }
    public void WriteDigitalOutput(uint instance, bool value)
    {
        if (client == null || deviceAddress == null) return;

        try
        {
            // 1. Convert bool to 0 or 1
            uint uintValue = value ? (uint)1 : (uint)0;

            // 2. Create the value with the ENUMERATED tag
            // Binary Outputs in BACnet are almost always Enumerated types
            var bValue = new BacnetValue(BacnetApplicationTags.BACNET_APPLICATION_TAG_ENUMERATED, uintValue);

            // The library requires an IList
            IList<BacnetValue> values = new List<BacnetValue> { bValue };

            // 3. Execute the Write
            // We add Priority 16. If your DDC is programmed to "Lock" this point, 
            // Priority 16 (lowest manual priority) is the safest way to override.
            bool success = client.WritePropertyRequest(
                deviceAddress,
                new BacnetObjectId(BacnetObjectTypes.OBJECT_BINARY_OUTPUT, instance),
                BacnetPropertyIds.PROP_PRESENT_VALUE,
                values,
                16); // The '16' here is the priority

            if (success)
                Console.WriteLine($"[Success] DO-{instance} set to {(value ? "ON" : "OFF")}");
            else
                Console.WriteLine($"[Failed] Device rejected write to DO-{instance}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error] Write Exception: {ex.Message}");
        }
    }

}
