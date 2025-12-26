// See https://aka.ms/new-console-template for more information

using MQTTnet;
using MQTTnet.Samples.Client;
using MQTTnet.Samples.Helpers;

Console.WriteLine("Hello, World!");

//await Client_Subscribe_Samples.Subscribe_Topic("192.168.178.100", "climate/office/1");
await Client_Subscribe_Samples.Handle_Received_Application_Message("192.168.178.100", "climate/office/1");

/*
static async Task Connect()
{
     //This sample creates a simple MQTT client and connects to a public broker.
     //
     //Always dispose the client when it is no longer used.
     // The default version of MQTT is 3.1.1.
     

    var mqttFactory = new MqttClientFactory();

    using var mqttClient = mqttFactory.CreateMqttClient();
    // Use builder classes where possible in this project.
    var mqttClientOptions = new MqttClientOptionsBuilder().WithTcpServer("broker.hivemq.com").Build();

    // This will throw an exception if the server is not available.
    // The result from this message returns additional data which was sent
    // from the server. Please refer to the MQTT protocol specification for details.
    var response = await mqttClient.ConnectAsync(mqttClientOptions, CancellationToken.None);

    Console.WriteLine("The MQTT client is connected.");

    response.DumpToConsole();

    // Send a clean disconnect to the server by calling _DisconnectAsync_. Without this the TCP connection
    // gets dropped and the server will handle this as a non-clean disconnect (see MQTT spec for details).
    var mqttClientDisconnectOptions = mqttFactory.CreateClientDisconnectOptionsBuilder().Build();

    await mqttClient.DisconnectAsync(mqttClientDisconnectOptions, CancellationToken.None);
}
*/