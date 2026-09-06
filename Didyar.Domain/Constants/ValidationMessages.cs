namespace Didyar.Domain.Constants;

public static class ValidationMessages
{
	public const string RequiredMessage = "لطفا {0} را وارد کنید";
	public const string MaxLengthMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد";
	public const string MinLengthMessage = "{0} نمی تواند کمتر از {1} کاراکتر باشد";
	public const string RegularExpressionMessage = "فرمت {0} وارد شده صحیح نیست";
	public const string CompareMessage = "{1} و {0} یکسان نیستند";
}
