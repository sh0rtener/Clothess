using System.Net.Mail;
using System.Text.RegularExpressions;
using Clothess.Core.Clothes;

namespace Clothess.Core;

public static class GuardException
{
    public static void ThrowIfObjectIsNull(object value, string name = "value")
    {
        if (value == null)
            throw new CoreException($"{name} не должно быть пустым");
    }

    public static void ThrowIfStringNullOrEmpty(string? value, string nameValue = "value")
    {
        string ex = $"{nameValue} не должно быть пустым";
        if (string.IsNullOrEmpty(value))
            throw new CoreException(ex);
    }

    public static string FormatString(string value)
    {
        ThrowIfStringNullOrEmpty(value);

        return value.Trim();
    }

    public static void ValidateCost(Money money)
    {
        ThrowIfObjectIsNull(money, nameof(Money));

        if (money.Cost < 0)
            throw new CoreException("Цена товара не может быть меньше нуля!");

        if (!Enum.IsDefined(money.Currency))
            throw new CoreException("Неверно определена валюта");
    }

    public static void ValidateEnums(int enumValue, Type enumType, string name = "value")
    {
        if (!Enum.IsDefined(enumType, enumValue))
            throw new CoreException($"Неверно определено значения для типа {name}");
    }

    public static void ValidatePhone(string phone)
    {
        var PhoneRegex = new Regex(
            @"^(\+7|8)[\s\-]?\(?\d{3}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$",
            RegexOptions.Compiled
        );

        if (string.IsNullOrEmpty(phone))
            throw new CoreException("Номер телефона заполнен неверно!");

        if (!PhoneRegex.IsMatch(phone))
            throw new CoreException("Номер телефона заполнен неверно!");
    }

    public static string FormatPhone(string phone)
    {
        ValidatePhone(phone);

        if (phone[0].Equals('8'))
            phone = "7" + phone[1..];
        return phone
            .Trim()
            .Replace("(", "")
            .Replace(")", "")
            .Replace("-", "")
            .Replace("+", "")
            .Replace(" ", "");
    }

    public static void ValidateEmail(string email)
    {
        GuardException.ThrowIfStringNullOrEmpty(email, nameof(email));
        if (new MailAddress(email).Address != email)
            throw new CoreException("Электронная почта заполнена неверно");
    }

    public static string FormatEmail(string email)
    {
        ValidateEmail(email);

        return email.ToLower().Trim();
    }
}
