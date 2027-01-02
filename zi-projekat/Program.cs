using zi_projekat.Algoritmi;
using System.Security.Cryptography;
using System.Text;

//var fs_cipher = new Foursquare("KLJUC", "FISHERMAN");
//var fs_crypted = fs_cipher.Encrypt("ATTACKATDAWN");

//Console.WriteLine("Foursquare kriptovano: " + fs_crypted);
//Console.WriteLine("Foursquare dekriptovano: " + fs_cipher.Decrypt(fs_crypted));

//var lea = new LEA(new byte[16]);
//byte[] plaintext = System.Text.Encoding.UTF8.GetBytes("FISHERMANSFRIEND");
//byte[] lea_crypt = lea.EncryptBlock(plaintext);
//byte[] lea_decrypt = lea.DecryptBlock(lea_crypt);

//Console.WriteLine("LEA kriptovano: " + System.Text.Encoding.UTF8.GetString(lea_crypt));
//Console.WriteLine("LEA dekriptovano: " + System.Text.Encoding.UTF8.GetString(lea_decrypt));

byte[] key = RandomNumberGenerator.GetBytes(16);
byte[] iv = RandomNumberGenerator.GetBytes(16);
var pcbc = new PCBC(key, iv);

string tekst = "Ovo je tajna poruka";
byte[] original = Encoding.UTF8.GetBytes(tekst);

var sifrovano = new MemoryStream();
pcbc.Encrypt(new MemoryStream(original), sifrovano);

var desifrovano = new MemoryStream();
pcbc.Decrypt(new MemoryStream(sifrovano.ToArray()), desifrovano, original.Length);

Console.WriteLine("Original: " + tekst);
Console.WriteLine("Original hex:   " + Convert.ToHexString(original));
Console.WriteLine("Ciphertext hex: " + Convert.ToHexString(sifrovano.ToArray()));
Console.WriteLine("Desifrovano: " + Encoding.UTF8.GetString(desifrovano.ToArray()));