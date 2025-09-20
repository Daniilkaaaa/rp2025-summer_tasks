using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ModelLib.Tests
{
    public class ContactsTests
    {
        public static TheoryData<string, string, string> ConstructorValidData => new()
        {
            { "John", "Doe", "Smith" },
            { "Alice", "", "Johnson" },
            { "Bob", "Michael", "" },
            { "Test", null!, null! },
        };

        public static TheoryData<string> ConstructorInvalidData => new()
        {
            { "" },
            { "   " },
            { null! },
        };

        public static TheoryData<string, PhoneNumber[]> AddPhoneNumberData => new()
        {
            { "Test", new[] { new PhoneNumber("+123") } },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456") } },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456"), new PhoneNumber("+789") } },
        };

        public static TheoryData<string, PhoneNumber[], PhoneNumber> RemovePhoneNumberData => new()
        {
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456") }, new PhoneNumber("+123") },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456"), new PhoneNumber("+789") }, new PhoneNumber("+456") },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456") }, new PhoneNumber("+456") },
        };

        public static TheoryData<string, PhoneNumber[], PhoneNumber> SetPrimaryPhoneNumberValidData => new()
        {
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456") }, new PhoneNumber("+456") },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456"), new PhoneNumber("+789") }, new PhoneNumber("+789") },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456") }, new PhoneNumber("+123") },
        };

        public static TheoryData<string, PhoneNumber[], PhoneNumber> SetPrimaryPhoneNumberInvalidData => new()
        {
            { "Test", new[] { new PhoneNumber("+123") }, new PhoneNumber("+456") },
            { "Test", new[] { new PhoneNumber("+123"), new PhoneNumber("+456") }, new PhoneNumber("+789") },
            { "Test", new[] { new PhoneNumber("+123") }, new PhoneNumber("+999") },
        };

        [Theory]
        [MemberData(nameof(ConstructorValidData))]
        public void Constructor_ValidName_SetsProperties(string firstName, string middleName, string lastName)
        {
            Contact contact = new Contact(firstName, middleName, lastName);

            Assert.Equal(firstName, contact.FirstName);
            Assert.Equal(middleName, contact.MiddleName);
            Assert.Equal(lastName, contact.LastName);
        }

        [Theory]
        [MemberData(nameof(ConstructorInvalidData))]
        public void Constructor_EmptyFirstName_ThrowsException(string firstName)
        {
            Assert.Throws<ArgumentException>(() => new Contact(firstName));
        }

        [Theory]
        [MemberData(nameof(AddPhoneNumberData))]
        public void AddPhoneNumber_AddsNumberAndSetsPrimary(string firstName, PhoneNumber[] phoneNumbers)
        {
            Contact contact = new Contact(firstName);

            foreach (PhoneNumber phone in phoneNumbers)
            {
                contact.AddPhoneNumber(phone);
            }

            Assert.Equal(phoneNumbers.Length, contact.PhoneNumbers.Count);
            Assert.Equal(phoneNumbers[0], contact.PrimaryPhoneNumber);
        }

        [Theory]
        [MemberData(nameof(RemovePhoneNumberData))]
        public void RemovePhoneNumber_RemovesNumberAndUpdatesPrimary(string firstName, PhoneNumber[] phoneNumbers, PhoneNumber numberToRemove)
        {
            Contact contact = new Contact(firstName);

            foreach (PhoneNumber phone in phoneNumbers)
            {
                contact.AddPhoneNumber(phone);
            }

            contact.RemovePhoneNumber(numberToRemove);

            Assert.Equal(phoneNumbers.Length - 1, contact.PhoneNumbers.Count);
            Assert.DoesNotContain(numberToRemove, contact.PhoneNumbers);
            if (contact.PhoneNumbers.Count > 0)
            {
                Assert.NotNull(contact.PrimaryPhoneNumber);
                Assert.Contains(contact.PrimaryPhoneNumber, contact.PhoneNumbers);
            }
        }

        [Theory]
        [MemberData(nameof(SetPrimaryPhoneNumberValidData))]
        public void SetPrimaryPhoneNumber_ValidNumber_SetsPrimary(string firstName, PhoneNumber[] phoneNumbers, PhoneNumber primaryNumber)
        {
            Contact contact = new Contact(firstName);

            foreach (PhoneNumber phone in phoneNumbers)
            {
                contact.AddPhoneNumber(phone);
            }

            contact.SetPrimaryPhoneNumber(primaryNumber);

            Assert.Equal(primaryNumber, contact.PrimaryPhoneNumber);
        }

        [Theory]
        [MemberData(nameof(SetPrimaryPhoneNumberInvalidData))]
        public void SetPrimaryPhoneNumber_NumberNotInContact_ThrowsException(string firstName, PhoneNumber[] phoneNumbers, PhoneNumber invalidNumber)
        {
            Contact contact = new Contact(firstName);

            foreach (PhoneNumber phone in phoneNumbers)
            {
                contact.AddPhoneNumber(phone);
            }

            Assert.Throws<ArgumentException>(() => contact.SetPrimaryPhoneNumber(invalidNumber));
        }
    }
}