using System;

namespace HorrorSchool.Exceptions
{
    public class PrematureEndingException : Exception
    {
        public string RequiredStoryFlag { get; }

        public PrematureEndingException(string requiredStoryFlag)
            : base($"Akses keluar ditolak: Tahap cerita '{requiredStoryFlag}' belum diselesaikan.")
        {
            RequiredStoryFlag = requiredStoryFlag;
        }

        public PrematureEndingException(string requiredStoryFlag, string customMessage)
            : base(customMessage)
        {
            RequiredStoryFlag = requiredStoryFlag;
        }
    }
}