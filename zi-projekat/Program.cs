using zi_projekat.Algoritmi;

var fs_cipher = new Foursquare("KLJUC", "FISHERMAN");
var fs_crypted = fs_cipher.Encrypt("ATTACKATDAWN");

Console.WriteLine("Foursquare kriptovano: " + fs_crypted);
Console.WriteLine("Foursquare dekriptovano: " + fs_cipher.Decrypt(fs_crypted));

var lea = new LEA(new byte[16]);
byte[] plaintext = System.Text.Encoding.UTF8.GetBytes("FISHERMANSFRIEND");
byte[] lea_crypt = lea.EncryptBlock(plaintext);
byte[] lea_decrypt = lea.DecryptBlock(lea_crypt);

Console.WriteLine("LEA kriptovano: " + System.Text.Encoding.UTF8.GetString(lea_crypt));
Console.WriteLine("LEA dekriptovano: " + System.Text.Encoding.UTF8.GetString(lea_decrypt));
