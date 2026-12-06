using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Didyar.Tozin.WindowsApp.Views.Controls;

/// <summary>
/// ComboBox با کادر جستجو داخل لیست. SelectedItem و Binding ها مثل ComboBox معمولی کار می‌کنند.
/// فقط با ItemsSource کار می‌کند. SearchMemberPath نام پراپرتی متنی هر آیتم است (مثلاً Text یا Title).
/// </summary>
public class SearchableComboBox : ComboBox
{
	static SearchableComboBox()
	{
		DefaultStyleKeyProperty.OverrideMetadata(
			typeof(SearchableComboBox), new FrameworkPropertyMetadata(typeof(ComboBox)));
	}

	public static readonly DependencyProperty SearchMemberPathProperty = DependencyProperty.Register(
		nameof(SearchMemberPath), typeof(string), typeof(SearchableComboBox), new PropertyMetadata(string.Empty));

	/// <summary>نام پراپرتی متنی آیتم‌ها که جستجو روی آن انجام می‌شود.</summary>
	public string SearchMemberPath
	{
		get => (string)GetValue(SearchMemberPathProperty);
		set => SetValue(SearchMemberPathProperty, value);
	}

	private TextBox? _searchBox;
	private ListBox? _list;
	private TextBlock? _noResults;
	private ICollectionView? _view;
	private string _query = string.Empty;

	public override void OnApplyTemplate()
	{
		if (_searchBox is not null)
		{
			_searchBox.TextChanged -= SearchBox_TextChanged;
			_searchBox.PreviewKeyDown -= SearchBox_PreviewKeyDown;
		}

		if (_list is not null)
			_list.PreviewMouseLeftButtonUp -= List_PreviewMouseLeftButtonUp;

		base.OnApplyTemplate();

		_searchBox = GetTemplateChild("PART_SearchBox") as TextBox;
		_list = GetTemplateChild("PART_List") as ListBox;
		_noResults = GetTemplateChild("PART_NoResults") as TextBlock;

		if (_searchBox is not null)
		{
			_searchBox.TextChanged += SearchBox_TextChanged;
			_searchBox.PreviewKeyDown += SearchBox_PreviewKeyDown;
		}

		if (_list is not null)
			_list.PreviewMouseLeftButtonUp += List_PreviewMouseLeftButtonUp;

		RebuildView();
	}

	protected override void OnItemsSourceChanged(System.Collections.IEnumerable oldValue, System.Collections.IEnumerable newValue)
	{
		base.OnItemsSourceChanged(oldValue, newValue);
		RebuildView();
	}

	/// <summary>View مستقل برای لیست پاپ‌آپ (نه View پیش‌فرض)، تا فیلتر آن روی انتخاب کامبو اثر نگذارد.</summary>
	private void RebuildView()
	{
		if (_list is null)
			return;

		if (ItemsSource is null)
		{
			_view = null;
			_list.ItemsSource = null;
			return;
		}

		_view = new CollectionViewSource { Source = ItemsSource }.View;
		_view.Filter = Matches;
		_view.CollectionChanged += (_, _) => UpdateNoResults();
		_list.ItemsSource = _view;
		UpdateNoResults();
	}

	// ───────────── باز و بسته شدن ─────────────

	protected override void OnDropDownOpened(EventArgs e)
	{
		base.OnDropDownOpened(e);

		if (_searchBox is not null)
			_searchBox.Text = string.Empty;

		ApplyFilter();

		Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
		{
			_searchBox?.Focus();
			if (_searchBox is not null)
				Keyboard.Focus(_searchBox);

			if (_list?.SelectedItem is { } selected)
				_list.ScrollIntoView(selected);
		}));
	}

	// ───────────── جستجو ─────────────

	private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		_query = _searchBox?.Text ?? string.Empty;
		ApplyFilter();
	}

	private void ApplyFilter()
	{
		if (_view is null || _list is null)
			return;

		_view.Refresh();
		UpdateNoResults();

		if (string.IsNullOrWhiteSpace(_query))
		{
			// بدون جستجو: آیتم انتخاب‌شده‌ی فعلی هایلایت می‌شود
			_list.SelectedItem = SelectedItem;
		}
		else
		{
			// حین جستجو: اولین نتیجه آماده‌ی Enter است
			_list.SelectedIndex = _list.Items.Count > 0 ? 0 : -1;
			if (_list.SelectedItem is { } first)
				_list.ScrollIntoView(first);
		}
	}

	private void UpdateNoResults()
	{
		if (_noResults is not null)
			_noResults.Visibility = _view is { IsEmpty: true } ? Visibility.Visible : Visibility.Collapsed;
	}

	private bool Matches(object item)
	{
		if (string.IsNullOrWhiteSpace(_query))
			return true;

		return Normalize(GetText(item)).Contains(Normalize(_query), StringComparison.OrdinalIgnoreCase);
	}

	private string GetText(object item)
	{
		if (string.IsNullOrEmpty(SearchMemberPath))
			return item.ToString() ?? string.Empty;

		return item.GetType().GetProperty(SearchMemberPath)?.GetValue(item)?.ToString() ?? string.Empty;
	}

	/// <summary>«ي/ك» عربی ← فارسی، ارقام فارسی/عربی ← انگلیسی، نیم‌فاصله ← فاصله.</summary>
	private static string Normalize(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
			return string.Empty;

		var chars = text.Trim().Select(c => c switch
		{
			'ي' => 'ی',
			'ك' => 'ک',
			'\u200c' => ' ',
			>= '\u06F0' and <= '\u06F9' => (char)('0' + (c - '\u06F0')),
			>= '\u0660' and <= '\u0669' => (char)('0' + (c - '\u0660')),
			_ => c
		});

		return new string(chars.ToArray());
	}

	// ───────────── انتخاب و کیبورد ─────────────

	private void SearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (_list is null)
			return;

		switch (e.Key)
		{
			case Key.Down:
				MoveSelection(+1);
				e.Handled = true;
				break;

			case Key.Up:
				MoveSelection(-1);
				e.Handled = true;
				break;

			case Key.Enter:
				if (_list.SelectedItem is { } picked)
					Choose(picked);
				e.Handled = true;
				break;

			case Key.Escape:
				IsDropDownOpen = false;
				Focus();
				e.Handled = true;
				break;
		}
	}

	private void MoveSelection(int step)
	{
		if (_list is null || _list.Items.Count == 0)
			return;

		var index = Math.Clamp(_list.SelectedIndex + step, 0, _list.Items.Count - 1);
		_list.SelectedIndex = index;
		_list.ScrollIntoView(_list.SelectedItem);
	}

	private void List_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		var d = e.OriginalSource as DependencyObject;
		while (d is not null && d is not ListBoxItem)
			d = VisualTreeHelper.GetParent(d);

		if (d is ListBoxItem { DataContext: { } data })
		{
			Choose(data);
			e.Handled = true;
		}
	}

	private void Choose(object item)
	{
		SelectedItem = item;
		IsDropDownOpen = false;
		Focus();
	}

	// وقتی فوکوس داخل کادر جستجو است، ComboBox نباید کلیدها و تایپ را برای خودش مصرف کند
	// (مثلاً جستجوی پیشوندی داخلی یا تغییر انتخاب با فلش‌ها)
	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (_searchBox is { IsKeyboardFocusWithin: true })
			return;

		base.OnKeyDown(e);
	}

	protected override void OnTextInput(TextCompositionEventArgs e)
	{
		if (_searchBox is { IsKeyboardFocusWithin: true })
			return;

		base.OnTextInput(e);
	}
}