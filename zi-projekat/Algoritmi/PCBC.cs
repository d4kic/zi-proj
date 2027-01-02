using System.Text;

namespace zi_projekat.Algoritmi
{
    public class PCBC
    {
        private const int size = 16;
        private readonly LEA lea;
        private readonly byte[] initVector;

        public PCBC(byte[] key, byte[] initVector)
        {
            if (initVector.Length != size)
                throw new Exception("IV mora imati 16 bajtova");
            this.initVector = initVector;
            lea = new LEA(key);
        }

        public void Encrypt(Stream input, Stream output)
        {
            using var reader = new BinaryReader(input, Encoding.UTF8, leaveOpen: true);
            byte[] plaintext;
            byte[] prev = (byte[])initVector.Clone();
            byte[] temp_res = new byte[size];
            while ((plaintext = reader.ReadBytes(size)).Length > 0)
            {
                Array.Resize(ref plaintext, size);   //dopuna nulama

                for (int i = 0; i < size; i++)
                    temp_res[i] = (byte)(plaintext[i] ^ prev[i]);

                byte[] cipher = lea.EncryptBlock(temp_res);
                output.Write(cipher);

                for (int i = 0; i < size; i++)
                    prev[i] = (byte)(plaintext[i] ^ cipher[i]);
            }
        }

        public void Decrypt(Stream input, Stream output, long originalLength)
        {
            if (originalLength < 0)
                throw new Exception("Neispravna originalna duzina");

            using var reader = new BinaryReader(input, Encoding.UTF8, leaveOpen: true);
            byte[] prev = (byte[])initVector.Clone();
            byte[] cipher;

            while ((cipher = reader.ReadBytes(size)).Length > 0)
            {
                if (cipher.Length != size)
                    throw new Exception("Neispravna duzina");

                byte[] plaintext = lea.DecryptBlock(cipher);

                for (int i = 0; i < size; i++)
                {
                    plaintext[i] ^= prev[i];
                    prev[i] = (byte)(plaintext[i] ^ cipher[i]);
                }

                int count = (int)Math.Min(size, originalLength);
                output.Write(plaintext, 0, count);
                originalLength -= count;
            }

            if (originalLength != 0)
                throw new Exception("Ciphertext je kraci od ocekivanog");
        }
    }
}
