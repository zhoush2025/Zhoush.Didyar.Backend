namespace Didyar.Application.Services.Interfaces;

public interface IReportService
{
	Stream ToExcel(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects);
	Stream ToPdf(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects);
	Stream ToWord(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects);

	#region Advanced

	/// <summary>
	/// نام data business object باید حتما Data باشد
	/// نام هدر data business object باید حتما Header باشد
	/// نام فوتر data business object در صورت وجود باید حتما Footer باشد
	/// نام تکست فیلد های data business object باید حتما با DataBody_ شروع شوند
	/// نام تکست فیلد های هدر data business object باید حتما با HeaderBody_ شروع شوند
	/// نام تکست فیلد های فوتر data business object در صورت وجود باید حتما با FooterBody_ شروع شوند
	/// یک ستون با نام RowNumber در فایل استیمول اضافه شود
	/// </summary>
	/// <param name="templateFile"></param>
	/// <param name="parameters"></param>
	/// <param name="businessObjects"></param>
	/// <param name="allColumns">لیست نام تمام ستون های گزارش</param>
	/// <param name="selectedColumns">لیست نام ستون های انتخابی برای نمایش</param>
	/// <returns></returns>
	/// <exception cref="ArgumentNullException"></exception>
	/// <exception cref="AppException"></exception>
	Stream ToAdvancedPdf(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects, List<string> allColumns, List<string> selectedColumns);
	/// <summary>
	/// نام data business object باید حتما Data باشد
	/// نام هدر data business object باید حتما Header باشد
	/// نام فوتر data business object در صورت وجود باید حتما Footer باشد
	/// نام تکست فیلد های data business object باید حتما با DataBody_ شروع شوند
	/// نام تکست فیلد های هدر data business object باید حتما با HeaderBody_ شروع شوند
	/// نام تکست فیلد های فوتر data business object در صورت وجود باید حتما با FooterBody_ شروع شوند
	/// یک ستون با نام RowNumber در فایل استیمول اضافه شود
	/// </summary>
	/// <param name="templateFile"></param>
	/// <param name="parameters"></param>
	/// <param name="businessObjects"></param>
	/// <param name="allColumns">لیست نام تمام ستون های گزارش</param>
	/// <param name="selectedColumns">لیست نام ستون های انتخابی برای نمایش</param>
	/// <returns></returns>
	/// <exception cref="ArgumentNullException"></exception>
	/// <exception cref="AppException"></exception>
	Stream ToAdvancedExcel(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects, List<string> allColumns, List<string> selectedColumns);
	/// <summary>
	/// نام data business object باید حتما Data باشد
	/// نام هدر data business object باید حتما Header باشد
	/// نام فوتر data business object در صورت وجود باید حتما Footer باشد
	/// نام تکست فیلد های data business object باید حتما با DataBody_ شروع شوند
	/// نام تکست فیلد های هدر data business object باید حتما با HeaderBody_ شروع شوند
	/// نام تکست فیلد های فوتر data business object در صورت وجود باید حتما با FooterBody_ شروع شوند
	/// یک ستون با نام RowNumber در فایل استیمول اضافه شود
	/// </summary>
	/// <param name="templateFile"></param>
	/// <param name="parameters"></param>
	/// <param name="businessObjects"></param>
	/// <param name="allColumns">لیست نام تمام ستون های گزارش</param>
	/// <param name="selectedColumns">لیست نام ستون های انتخابی برای نمایش</param>
	/// <returns></returns>
	/// <exception cref="ArgumentNullException"></exception>
	/// <exception cref="AppException"></exception>
	Stream ToAdvancedWord(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects, List<string> allColumns, List<string> selectedColumns);
	#endregion
}
