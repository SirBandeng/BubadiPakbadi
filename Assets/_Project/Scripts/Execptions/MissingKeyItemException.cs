using System;

namespace HorrorSchool.Exceptions
{
    public class MissingKeyItemException : Exception
    {
        public string MissingItemID { get; }

        public MissingKeyItemException(string missingItemID)
            : base($"Interaksi gagal: Item wajib '{missingItemID}' tidak ditemukan di inventaris pemain.")
        {
            MissingItemID = missingItemID;
        }

        public MissingKeyItemException(string missingItemID, string customMessage)
            : base(customMessage)
        {
            MissingItemID = missingItemID;
        }
    }
}
