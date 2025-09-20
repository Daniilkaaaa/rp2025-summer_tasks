using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ModelLib
{
    public class Contact
    {
        private string firstName;
        private string? middleName;
        private string? lastName;
        private readonly List<PhoneNumber> phoneNumbers = new();
        private PhoneNumber? primaryPhoneNumber;

        public Contact(string firstName, string? middleName = null, string? lastName = null)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("First name cannot be empty or whitespace.", nameof(firstName));
            }

            this.firstName = firstName.Trim();
            this.middleName = middleName?.Trim();
            this.lastName = lastName?.Trim();
        }

        public string FirstName
        {
            get => firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("First name cannot be empty or whitespace.");
                }

                firstName = value.Trim();
            }
        }

        public string? MiddleName
        {
            get => middleName;
            set => middleName = value?.Trim();
        }

        public string? LastName
        {
            get => lastName;
            set => lastName = value?.Trim();
        }

        public ReadOnlyCollection<PhoneNumber> PhoneNumbers => phoneNumbers.AsReadOnly();

        public PhoneNumber? PrimaryPhoneNumber => primaryPhoneNumber;

        public void AddPhoneNumber(PhoneNumber value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (!phoneNumbers.Contains(value))
            {
                phoneNumbers.Add(value);

                if (phoneNumbers.Count == 1)
                {
                    primaryPhoneNumber = value;
                }
            }
        }

        public void RemovePhoneNumber(PhoneNumber value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (phoneNumbers.Remove(value))
            {
                if (primaryPhoneNumber != null && primaryPhoneNumber.Equals(value))
                {
                    primaryPhoneNumber = phoneNumbers.FirstOrDefault();
                }
            }
        }

        public void SetPrimaryPhoneNumber(PhoneNumber value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (!phoneNumbers.Contains(value))
            {
                throw new ArgumentException("Phone number must be added to contact before being set as primary.");
            }

            primaryPhoneNumber = value;
        }
    }
}