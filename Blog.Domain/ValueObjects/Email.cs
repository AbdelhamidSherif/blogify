using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Blog.Domain.ValueObjects
{
    public class Email
    {
        private static readonly Regex EmailRegex = new(
          @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$",
          RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase
      );

        private Email(string value = "") => Value = value;

        public string Value { get; private init; }

        public static Email Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email is required.", nameof(value));

            var normalized = value.Trim().ToLowerInvariant();

            if (!EmailRegex.IsMatch(normalized))
                throw new ArgumentException("Email formate is invalide.", nameof(value));

            return new Email(normalized);
        }

        public override bool Equals(object? obj) => obj is Email email && Value.Equals(email.Value, StringComparison.InvariantCultureIgnoreCase);

        public override int GetHashCode() => Value.ToLowerInvariant().GetHashCode();

        public override string ToString() => Value;




    }
}
