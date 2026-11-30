using Didyar.Tozin.WindowsApp.Helpers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Didyar.Tozin.WindowsApp.Views.Controls;

/// <summary>
/// پلاک ایرانی: P1 = دو رقم اول، P2 = حرف وسط، P3 = سه رقم، P4 = کد شهر (دو رقم).
/// ورود اطلاعات با کیبورد و پرش خودکار بین باکس‌ها؛ Backspace روی باکس خالی به باکس قبلی برمی‌گردد.
/// </summary>
public partial class IranianPlateControl : UserControl
{
	// حرف‌های مجاز پلاک (به‌علاوه‌ی D و S برای پلاک‌های ویژه)؛ «الف» جداگانه مدیریت می‌شود
	private const string AllowedLetters = "بپتثجدزژسشصطعفقکگلمنوهی";

	// ───────────── رنگ پلاک بر اساس حرف (معادل getPlateColor / getTextColor در انگولار) ─────────────

	private static readonly Brush PlateWhite = Frozen("#FFFFFF");
	private static readonly Brush PlateYellow = Frozen("#FDCA14");
	private static readonly Brush PlateGreen = Frozen("#005429");
	private static readonly Brush PlateRed = Frozen("#ED1B24");
	private static readonly Brush TextBlack = Frozen("#000000");
	private static readonly Brush TextWhite = Frozen("#FFFFFF");

	public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(
	nameof(IsReadOnly), typeof(bool), typeof(IranianPlateControl),
	new PropertyMetadata(false, (d, _) => ((IranianPlateControl)d).ApplyReadOnly()));

	/// <summary>true یعنی پلاک فقط نمایشی است: ورود، چسباندن و فوکوس غیرفعال می‌شود.</summary>
	public bool IsReadOnly
	{
		get => (bool)GetValue(IsReadOnlyProperty);
		set => SetValue(IsReadOnlyProperty, value);
	}

	private void ApplyReadOnly()
	{
		foreach (var box in new[] { P1Box, LetterBox, P3Box, P4Box })
		{
			box.IsReadOnly = IsReadOnly;
			box.Focusable = !IsReadOnly;
			box.IsTabStop = !IsReadOnly;
			box.Cursor = IsReadOnly ? Cursors.Arrow : null;
		}
	}

	private static Brush Frozen(string hex)
	{
		var brush = (Brush)new BrushConverter().ConvertFromString(hex)!;
		brush.Freeze();
		return brush;
	}

	/// <summary>رنگ زمینه و رنگ متن پلاک برای حرف وسط.</summary>
	private static (Brush Background, Brush Foreground) GetPlateColors(string? letter) => letter switch
	{
		"ت" or "ع" or "ک" => (PlateYellow, TextBlack),   // زرد
		"پ" or "ث" => (PlateGreen, TextWhite),            // سبز تیره
		"آ" => (PlateRed, TextWhite),                      // قرمز
		_ => (PlateWhite, TextBlack)                       // سفید
	};

	private void UpdatePlateColors()
	{
		var (background, foreground) = GetPlateColors(P2);

		PlateBorder.Background = background;

		P1Box.Foreground = foreground;
		LetterBox.Foreground = foreground;
		P3Box.Foreground = foreground;
		P4Box.Foreground = foreground;

		IranText.Foreground = foreground;
		CityDivider.BorderBrush = foreground;
	}

	private static void OnP2Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		=> ((IranianPlateControl)d).UpdatePlateColors();

	public IranianPlateControl()
	{
		InitializeComponent();
		UpdatePlateColors();
	}

	public static readonly DependencyProperty P1Property = Register(nameof(P1));
	public static readonly DependencyProperty P2Property = Register(nameof(P2), OnP2Changed);
	public static readonly DependencyProperty P3Property = Register(nameof(P3));
	public static readonly DependencyProperty P4Property = Register(nameof(P4));

	/// <summary>دو رقم اول</summary>
	public string P1 { get => (string)GetValue(P1Property); set => SetValue(P1Property, value); }

	/// <summary>حرف وسط</summary>
	public string P2 { get => (string)GetValue(P2Property); set => SetValue(P2Property, value); }

	/// <summary>سه رقم</summary>
	public string P3 { get => (string)GetValue(P3Property); set => SetValue(P3Property, value); }

	/// <summary>کد شهر (دو رقم آخر)</summary>
	public string P4 { get => (string)GetValue(P4Property); set => SetValue(P4Property, value); }

	private static DependencyProperty Register(string name, PropertyChangedCallback? onChanged = null) =>
		DependencyProperty.Register(
			name, typeof(string), typeof(IranianPlateControl),
			new FrameworkPropertyMetadata(
				string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, onChanged));

	// ───────────── باکس‌های رقمی ─────────────

	private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = true;

		if (IsReadOnly) return;

		var tb = (TextBox)sender;
		var digits = DigitHelper.NormalizeDigits(e.Text); // ارقام فارسی/عربی هم قبول می‌شوند
		if (digits.Length == 0)
			return;

		var start = tb.SelectionStart;
		var text = tb.Text.Remove(start, tb.SelectionLength).Insert(start, digits);
		if (text.Length > tb.MaxLength)
			return;

		tb.Text = text;
		tb.CaretIndex = start + digits.Length;
	}

	private void Digits_Pasting(object sender, DataObjectPastingEventArgs e)
	{
		e.CancelCommand();

		if (IsReadOnly) return;

		if (e.DataObject.GetData(DataFormats.UnicodeText) is not string pasted)
			return;

		var tb = (TextBox)sender;
		var digits = DigitHelper.NormalizeDigits(pasted);
		if (digits.Length == 0)
			return;

		var start = tb.SelectionStart;
		var text = tb.Text.Remove(start, tb.SelectionLength).Insert(start, digits);
		if (text.Length > tb.MaxLength)
			text = text[..tb.MaxLength];

		tb.Text = text;
		tb.CaretIndex = text.Length;
	}

	private void Box_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (IsReadOnly) { e.Handled = true; return; }

		var tb = (TextBox)sender;

		if (e.Key == Key.Space)
		{
			e.Handled = true;
			return;
		}

		// Backspace روی باکس خالی → برگشت به باکس قبلی
		if (e.Key == Key.Back && tb.Text.Length == 0)
		{
			var previous = ReferenceEquals(tb, P3Box) ? LetterBox
						 : ReferenceEquals(tb, P4Box) ? P3Box
						 : null;

			if (previous is not null)
			{
				previous.Focus();
				previous.CaretIndex = previous.Text.Length;
				e.Handled = true;
			}
		}
	}

	private void Box_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		=> ((TextBox)sender).SelectAll();

	// ───────────── پرش خودکار ─────────────

	private void P1Box_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (P1Box.IsKeyboardFocused && P1Box.Text.Length == P1Box.MaxLength)
			LetterBox.Focus();
	}

	private void P3Box_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (P3Box.IsKeyboardFocused && P3Box.Text.Length == P3Box.MaxLength)
			P4Box.Focus();
	}

	// ───────────── باکس حرف ─────────────

	private void Letter_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = true;

		if (IsReadOnly) return;

		var letter = NormalizeLetter(e.Text);
		if (letter is null)
			return;

		P2 = letter;
		P3Box.Focus();
	}

	private void Letter_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (IsReadOnly) { e.Handled = true; return; }

		switch (e.Key)
		{
			case Key.Space:
				e.Handled = true;
				break;

			case Key.Delete:
				P2 = string.Empty;
				e.Handled = true;
				break;

			case Key.Back:
				if (string.IsNullOrEmpty(P2))
				{
					P1Box.Focus();
					P1Box.CaretIndex = P1Box.Text.Length;
				}
				else
				{
					P2 = string.Empty;
				}
				e.Handled = true;
				break;
		}
	}

	private void Letter_Pasting(object sender, DataObjectPastingEventArgs e) => e.CancelCommand();

	/// <summary>ورودی کاربر را به یکی از حرف‌های مجاز پلاک تبدیل می‌کند؛ اگر مجاز نبود null.</summary>
	private static string? NormalizeLetter(string? input)
	{
		if (string.IsNullOrEmpty(input) || input.Length != 1)
			return null;

		return input[0] switch
		{
			'آ' => "آ",                 // قرمز (جدا از «الف» تا رنگش اعمال شود)
			'ا' or 'أ' => "الف",
			'ي' => "ی",
			'ك' => "ک",
			'd' or 'D' => "D",
			's' or 'S' => "S",
			var c when AllowedLetters.Contains(c) => c.ToString(),
			_ => null
		};
	}
}