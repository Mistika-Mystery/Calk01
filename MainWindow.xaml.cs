using System;///Подключает базовые типы и утилиты .NET (например Exception, Math)
using System.Collections.Generic; ///Подключает коллекции (List, Dictionary и т.д.).
using System.Linq;///Подключает LINQ-операторы для удобной работы с набором данных (Select, Where и т.д.).
using System.Text;///Подключает типы для работы со строками/кодировками (StringBuilder и Encoding).
using System.Text.RegularExpressions;///Подключает класс Regex — регулярные выражения для проверки текста.
using System.Threading.Tasks;///Подключает типы для асинхронного программирования (Task, async/await).
using System.Windows;///Нужен для типов WPF, например Window
using System.Windows.Controls;///Подключает элементы управления WPF (TextBox, Button, Label и т.д.).
using System.Windows.Data;///Подключает механизмы привязки данных (Binding, IValueConverter).
using System.Windows.Documents;///Поддержка документации и форматированного текста (FlowDocument).
using System.Windows.Input;///Нужен для событий ввода (TextCompositionEventArgs и обработка вставки)
using System.Windows.Media;///Поддержка кистей, цветов, трансформаций и графики.
using System.Windows.Media.Imaging;///Работа с растровыми изображениями (BitmapImage).
using System.Windows.Navigation;///Поддержка навигации между страницами.
using System.Windows.Shapes;///Простые геометрические фигуры (Rectangle, Ellipse).



namespace Calk01 ///Объявляет пространство имён проекта. Все классы внутри сгруппированы под этим именем
{

    public partial class MainWindow : Window ///Определение главного окна приложения.
        ///Класс частичный (partial) потому что XAML генерирует вторую часть класса. Наследует Window — базовый тип для окна WPF
    {
        private const int MinValue = -999;
        private const int MaxValue = 999;
        /// Константы: минимальное и максимальное допустимые значения для ввода (используются в проверках).
      
        private static readonly Regex IntRegex = new Regex(@"^[+-]?\d+$");
        /// Регулярка, которая проверяет, что строка — целое число: необязательный знак + или -, затем одна или более цифр. readonly — создаётся один раз.
        
        public MainWindow() ///Конструктор окна
        {
            InitializeComponent();
            /// автоматически сгенерированный метод, который создаёт элементы интерфейса из XAML и привязывает их к полям (например TxtNumber1).
            
            TxtNumber1.PreviewTextInput += IntegerOnly_PreviewTextInput;
            TxtNumber2.PreviewTextInput += IntegerOnly_PreviewTextInput;
            ///Подписываемся на событие PreviewTextInput для двух текстовых полей.
            ///Это событие вызывается при вводе символа — позволяет блокировать нежелательные символы во время набора.
            
            DataObject.AddPastingHandler(TxtNumber1, OnPaste);
            DataObject.AddPastingHandler(TxtNumber2, OnPaste);
            ///Добавляем обработчик вставки(Ctrl + V, меню) для полей — чтобы тоже валидировать вставляемый текст.
        }
      
        
        private void IntegerOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        /// Создаем приватный метод: Запрещающий ввод недопустимых символов (разрешены только цифры, с возможными знаками + или -):
        /// Обработчик ввода символа. sender — текстовое поле; e.Text — вводимый фрагмент       
        {
            string prospective = GetProspectiveText((TextBox)sender, e.Text);
            ///GetProspectiveText формирует строку, которая получится если вставить этот ввод в текущее положение курсора.
            
            e.Handled = !IsPotentialIntegerInput(prospective);
            ///e.Handled = true блокирует ввод, если результат недопустим.
            ///IsPotentialIntegerInput проверяет, является ли получившаяся строка допустимой (либо частичная допустимая при наборе, либо полностью валидная).
        }

        private void OnPaste(object sender, DataObjectPastingEventArgs e)
        ///Соездаем приватный метод:Обработчик вставки,
        ///который вызывается при попытке вставить данные в TextBox (через Ctrl+V или "Вставить").
        {
            if (e.DataObject.GetDataPresent(typeof(string)))///Проверяет, есть ли в буфере обмена текст (string). Если нет — вставка не допускается.
            {
                string pasteText = (string)e.DataObject.GetData(typeof(string));///Получает текст, который пытаются вставить, и сохраняет его в pasteText.
                var tb = (TextBox)sender;///Приводит отправителя события к TextBox — поле, в которое вставляют.
                string prospective = GetProspectiveText(tb, pasteText);///Вызывает вспомогательный метод, который формирует строку, как она будет выглядеть после вставки (учитывает текущее положение курсора и выделение).
                if (!IsPotentialIntegerInput(prospective))
                    e.CancelCommand();
                ///Проверяет, является ли получившаяся строка допустимой как целое число в пределах или как допустимая промежуточная форма (например "-" или "+").
                ///Если нет — отменяет команду вставки (e.CancelCommand()), то есть вставка не произойдёт.
            }
            else ///Если в буфере нет текста (например изображение или другой формат).
            {
                e.CancelCommand();
                 ///Отменяет вставку

            }
        }

        private string GetProspectiveText(TextBox tb, string newText)
        ///Вспомогательный метод: собирает строку, как она будет выглядеть после вставки/ввода.
        ///Берёт текст до курсора, добавляет новый фрагмент, затем остаток после выделения
        {
            var text = tb.Text;
            int selStart = tb.SelectionStart;
            int selLen = tb.SelectionLength;
            string result = text.Substring(0, selStart) + newText + text.Substring(selStart + selLen);
            return result;
        }

        
        private bool IsPotentialIntegerInput(string s)
        /// Разрешаем строки, которые могут быть допустимыми целыми числами в заданном диапазоне (включая частичные варианты при вводе)
        
        {
            if (string.IsNullOrEmpty(s)) return true;  /// Пустая строка
            if (s == "+" || s == "-") return true; ///  "+" или "-" — допустимы (пользователь ещё печатает)
            if (!IntRegex.IsMatch(s)) return false;/// Если не совпадает с шаблоном целого числа — запрещаем
            /// Если строка не соответствует шаблону полного целого числа — запрещаем
            if (s.Length > 5) return false; ///Pащита от слишком длинных строк (учитывает знак)
            if (int.TryParse(s, out int val))
            {
                return val >= MinValue && val <= MaxValue;
                ///Если удалось распарсить — проверяем, что число в допустимых границах
            }
            return false;
        }

        private bool TryGetValidatedInputs(out int a, out int b)
        /// Очищаем тексты меток ошибок и статус — убираем старые сообщения перед новой проверкой.
        {
            LblErr1.Text = "";
            LblErr2.Text = "";
            LblStatus.Text = "";
            bool ok = true;///Флаг, который показывает, что пока всё валидно; если найдём ошибку, установим в false

            if (!ValidateTextBox(TxtNumber1.Text, out a, out string err1))
            /// Вызываем ValidateTextBox для первого поля:
            /// - передаём текст из TxtNumber1;
            /// - если валидация прошла, out a получит число;
            /// - если нет, err1 получит сообщение об ошибке.
            {
                /// При неудаче записываем сообщение в LblErr1 и помечаем ok = false.
                LblErr1.Text = err1;
                ok = false;

            }

            if (!ValidateTextBox(TxtNumber2.Text, out b, out string err2))
            /// То же самое для второго поля: при ошибке выводим err2 в LblErr2 и ставим ok = false.
            {
                LblErr2.Text = err2;
                ok = false;
            }

            return ok; ///Возвращаем true, если оба поля валидны (ok остался true), иначе false.
        }

        private bool ValidateTextBox(string text, out int value, out string error)
        {
            /// Инициализируем выходные параметры — по умолчанию 0 и пустая строка.
            value = 0;
            error = "";
            if (string.IsNullOrWhiteSpace(text))
            ///Если строка пустая или только пробелы — возвращаем ошибку "Обязательное поле".
            {
                error = "Обязательное поле";
                return false;
            }
            text = text.Trim(); ///Убираем ведущие и завершающие пробелы перед дальнейшей проверкой.

            if (!IntRegex.IsMatch(text))
            /// Проверяем регуляркой: строка должна соответствовать формату целого числа (опциональный знак и цифры).
            /// Если нет — возвращаем "Неверный формат".
            {
                error = "Неверный формат";
                return false;
            }
            if (!int.TryParse(text, out int val))
            ///Пытаемся распарсить в int. Если не удаётся (например слишком большое число) — возвращаем ошибку о диапазоне.
            {
                error = "Число вне диапазона";
                return false;
            }
            if (val < MinValue || val > MaxValue)
            /// Если число успешно распарсилось, проверяем, что оно внутри заранее заданных границ.
            /// При выходе за границы возвращаем сообщение с нужным диапазоном.
            {
                error = $"Требуется {MinValue}…{MaxValue}";
                return false;
            }
            /// Если всё прошло — записываем распарсенное значение в выходной параметр и возвращаем true.
            value = val;
            return true;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetValidatedInputs(out int a, out int b)) return;/// Получаем и валидируем оба поля; если хотя бы одно не прошло проверку, просто выходим (ничего не вычисляем).
            long result = (long)a + b; /// Складываем значения в типе long, чтобы избежать промежуточного переполнения при сумме двух int.
            if (result < int.MinValue || result > int.MaxValue) ///Если результат не помещается обратно в int, показываем сообщение об ошибке и очищаем поле результата.
            {
                LblStatus.Text = "Результат вне допустимого целого диапазона.";
                TxtResult.Text = "";
                return;
            }
            TxtResult.Text = result.ToString();///Если всё в порядке — записываем результат в текстовое поле (приводим число к строке).
        }

        private void BtnSubtract_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetValidatedInputs(out int a, out int b)) return; /// Получаем и валидируем оба поля; если хотя бы одно не прошло проверку, просто выходим (ничего не вычисляем).
            long result = (long)a - b; /// Вычисляем разность в long, чтобы обнаружить возможное переполнение int.
            if (result < int.MinValue || result > int.MaxValue) ///Если результат не помещается в int, показываем сообщение и очищаем результат.
            {
                LblStatus.Text = "Результат вне допустимого целого диапазона.";
                TxtResult.Text = "";
                return;
            }
            TxtResult.Text = result.ToString(); ///Записываем результат в текстовое поле (конвертация в строку).
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        ///Очищаем все поля ввода, поле результата и все метки ошибок/статуса — возвращаем интерфейс в начальное состояние.
        {
            TxtNumber1.Text = "";
            TxtNumber2.Text = "";
            TxtResult.Text = "";
            LblErr1.Text = "";
            LblErr2.Text = "";
            LblStatus.Text = "";
        }
    }
}
