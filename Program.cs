using DesafioPOO.Models;



Console.WriteLine("Smartphone Nokia");
Nokia nokia = new Nokia(numero: "1198", modelo: "n99", imei: "123", memoria: 60);
nokia.Ligar();
nokia.InstalarAplicativo("Whatsapp");

Console.WriteLine("Smartphone Iphone");

Iphone iphone = new Iphone(numero:"1178", modelo: "i16", imei: "321", memoria: 60);
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Telegram");

