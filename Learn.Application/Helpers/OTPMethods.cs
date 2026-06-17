using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.Helper
{
    public static class OTPMethods
    {

        public static string GenerateOTP(Guid userId, string sharedSecretKey, int otpExpirationMinutes)
        {
            byte[] userIdBytes =userId.ToByteArray();
            // byte[] userIdBytes = BitConverter.GetBytes(userId);
            byte[] sharedSecretKeyBytes = Encoding.ASCII.GetBytes(sharedSecretKey);

            HMACSHA1 hmac = new HMACSHA1(sharedSecretKeyBytes);
            byte[] timeBytes = BitConverter.GetBytes(DateTime.UtcNow.Ticks / TimeSpan.TicksPerSecond / otpExpirationMinutes);

            byte[] data = new byte[userIdBytes.Length + timeBytes.Length];
            Buffer.BlockCopy(userIdBytes, 0, data, 0, userIdBytes.Length);
            Buffer.BlockCopy(timeBytes, 0, data, userIdBytes.Length, timeBytes.Length);

            byte[] hash = hmac.ComputeHash(data);
            int offset = hash[hash.Length - 1] & 0x0F;
            int otpValue = (hash[offset] & 0x7F) << 24 | (hash[offset + 1] & 0xFF) << 16 | (hash[offset + 2] & 0xFF) << 8 | (hash[offset + 3] & 0xFF);

            return (otpValue % 1000000).ToString("D6"); // Formats the OTP as a 6-digit string
        }

        public static bool ValidateOTP(Guid userId, string otp, string sharedSecretKey, int otpExpirationMinutes)
        {
            string generatedOTP = GenerateOTP(userId, sharedSecretKey, otpExpirationMinutes);

            // Compare the generated OTP with the provided OTP and check if it's not expired
            if (otp == generatedOTP && !IsOTPExpired(userId, otpExpirationMinutes))
            {
                return true;
            }

            return false;
        }

        public static bool IsOTPExpired(Guid userId, int otpExpirationMinutes)
        {
            // Simulating OTP expiration check by comparing the current time with the OTP generation time
            DateTime otpGenerationTime = DateTime.UtcNow.AddMinutes(-otpExpirationMinutes);
            DateTime currentTime = DateTime.UtcNow;

            // You may retrieve the actual OTP generation time for the given user ID from your data store

            if (otpGenerationTime <= currentTime)
            {
                return false; // OTP is not expired
            }

            return true; // OTP is expired
        }

    }
}
