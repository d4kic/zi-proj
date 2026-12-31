using System.Numerics;

namespace zi_projekat.Algoritmi
{ 
    public class LEA
    {
        private const int r = 24;
        private readonly uint[] konstante = {
            0xc3efe9db, 0x44626b02, 0x79e27c8a, 0x78df30ec
        };
        private readonly uint[][] roundKeys = new uint[r][];

        public LEA(byte[] k)
        {
            if (k.Length != 16)
                throw new Exception("LEA-128 ključ mora imati 16 bajtova.");

            uint[] t = new uint[4]; 
            for (int i = 0; i < 4; i++)
                t[i] = BitConverter.ToUInt32(k, i * 4);

            for (int i = 0; i < r; i++)
            {
                uint d = konstante[i % 4];
                t[0] = BitOperations.RotateLeft(t[0] + BitOperations.RotateLeft(d, i), 1);
                t[1] = BitOperations.RotateLeft(t[1] + BitOperations.RotateLeft(d, i + 1), 3);
                t[2] = BitOperations.RotateLeft(t[2] + BitOperations.RotateLeft(d, i + 2), 6);
                t[3] = BitOperations.RotateLeft(t[3] + BitOperations.RotateLeft(d, i + 3), 11);
                roundKeys[i] = new uint[] { t[0], t[1], t[2], t[1], t[3], t[1] };
            }
        }

        public byte[] EncryptBlock(byte[] text)
        {
            uint x0 = BitConverter.ToUInt32(text, 0);
            uint x1 = BitConverter.ToUInt32(text, 4);
            uint x2 = BitConverter.ToUInt32(text, 8);
            uint x3 = BitConverter.ToUInt32(text, 12);

            for (int i = 0; i < r; i++)
            {
                uint[] k = roundKeys[i];
                uint temp0 = BitOperations.RotateLeft((x0 ^ k[0]) + (x1 ^ k[1]), 9);
                uint temp1 = BitOperations.RotateRight((x1 ^ k[2]) + (x2 ^ k[3]), 5);
                uint temp2 = BitOperations.RotateRight((x2 ^ k[4]) + (x3 ^ k[5]), 3);

                x3 = x0; 
                x0 = temp0; 
                x1 = temp1; 
                x2 = temp2;
            }
            return ToBytes(x0, x1, x2, x3);
        }

        public byte[] DecryptBlock(byte[] input)
        {
            uint x0 = BitConverter.ToUInt32(input, 0);
            uint x1 = BitConverter.ToUInt32(input, 4);
            uint x2 = BitConverter.ToUInt32(input, 8);
            uint x3 = BitConverter.ToUInt32(input, 12);

            for (int i = r - 1; i >= 0; i--)
            {
                uint[] k = roundKeys[i];
                uint temp0 = x3;
                uint temp1 = (BitOperations.RotateRight(x0, 9) - (temp0 ^ k[0])) ^ k[1];
                uint temp2 = (BitOperations.RotateLeft(x1, 5) - (temp1 ^ k[2])) ^ k[3];
                uint temp3 = (BitOperations.RotateLeft(x2, 3) - (temp2 ^ k[4])) ^ k[5];

                x0 = temp0; 
                x1 = temp1; 
                x2 = temp2; 
                x3 = temp3;
            }
            return ToBytes(x0, x1, x2, x3);
        }

        private static byte[] ToBytes(uint x0, uint x1, uint x2, uint x3)
        {
            byte[] result = new byte[16];
            Buffer.BlockCopy(new uint[] { x0, x1, x2, x3 }, 0, result, 0, 16);
            return result;
        }   
    }
}