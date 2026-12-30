using zi_projekat.Algoritmi;

var cipher = new Foursquare("KLJUC", "FISHERMAN");
var kriptovano = cipher.Encrypt("ATTACKATDAWN");

Console.WriteLine(kriptovano);
Console.WriteLine(cipher.Decrypt(kriptovano));