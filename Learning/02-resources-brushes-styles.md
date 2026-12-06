# Занятие 2. Ресурсы, кисти и стили WPF

## Цель

Разобраться, как хранить оформление централизованно и применять его в разных местах приложения. Это тема практической работы №8.

## Ресурсы и ResourceDictionary

Ресурс WPF — объект, который помещён в словарь ресурсов и может использоваться повторно. Это может быть кисть, стиль, шаблон или другой объект.

ResourceDictionary — словарь пар «ключ — объект». Ключ задаётся через x:Key. В проекте есть Resources/Colors.xaml с базовыми кистями и Resources/Controls.xaml с общими стилями элементов управления.

Откройте App.xaml. Внутри Application.Resources находится ResourceDictionary, который подключает внешние словари через MergedDictionaries.

~~~xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="Resources/Colors.xaml"/>
            <ResourceDictionary Source="Resources/Controls.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
~~~

Так словари не нужно копировать в каждое окно. Ресурсы доступны всему приложению.

## StaticResource и DynamicResource

~~~xml
<Window Background="{StaticResource PageBackground}">
~~~

StaticResource ищет ресурс при загрузке значения свойства. Это обычный выбор для цветов и стилей, которые не должны динамически подменяться во время работы.

DynamicResource сохраняет динамическую ссылку. Когда ресурс заменяется в словаре более высокого уровня, свойство может получить новое значение. В проекте Foreground глобального сообщения использует DynamicResource AccentColor.

Не путайте DynamicResource с привязкой данных: это механизм поиска ресурсов WPF, а не Binding.

## Области видимости

Ресурсы можно размещать на конкретном элементе, в окне, в приложении или во внешнем словаре.

- Локальный ресурс доступен элементу и его дочерним элементам.
- Ресурс окна доступен в пределах окна.
- Ресурс приложения доступен во всём приложении.
- Внешний ResourceDictionary позволяет вынести ресурсы в отдельный XAML-файл.

Если два словаря содержат одинаковый ключ, порядок словарей и область поиска влияют на то, какой ресурс будет найден. Поэтому ключи должны иметь понятные и уникальные имена.

## Кисти

Brush — объект, которым WPF закрашивает область или текст. Основные варианты:

- SolidColorBrush — сплошной цвет.
- LinearGradientBrush — линейный градиент.
- RadialGradientBrush — радиальный градиент.
- ImageBrush — изображение как заливка.
- DrawingBrush — заливка графическим рисунком.

SolidColorBrush задаёт один цвет. LinearGradientBrush плавно переходит между GradientStop. ImageBrush использует картинку и может растягивать или повторять её в области.

## LinearGradientBrush

В Views/ShelterView.xaml у поля AnimalSearchBox есть локальный ресурс AnimalSearchTextBrush.

~~~xml
<TextBox.Resources>
    <LinearGradientBrush x:Key="AnimalSearchTextBrush"
                         StartPoint="0,0" EndPoint="1,0">
        <GradientStop Color="#456C83" Offset="0"/>
        <GradientStop Color="#8B55A5" Offset="0.5"/>
        <GradientStop Color="#D17A55" Offset="1"/>
    </LinearGradientBrush>
</TextBox.Resources>
<TextBox.Foreground>
    <StaticResource ResourceKey="AnimalSearchTextBrush"/>
</TextBox.Foreground>
~~~

StartPoint и EndPoint задают направление градиента. GradientStop задаёт цвет на определённой позиции. Offset находится в диапазоне от 0 до 1. Foreground определяет кисть текста.

Кисть объявлена внутри Resources самого TextBox — поэтому она локальная, а не глобальная.

## Style

Style — набор Setter, которые задают свойства элементов. Например, общий стиль Button определяет Padding, Margin, Background, Foreground и курсор.

Стиль с TargetType Button без x:Key становится неявным стилем: он автоматически применяется к кнопкам в области действия словаря. Стиль с x:Key применялся бы только при явном обращении к нему.

## Практика

1. Открой Resources/Colors.xaml и измени AccentColor.
2. Запусти приложение и найди, где поменялся цвет.
3. В Resources/Controls.xaml измени Padding стиля Button и посмотри, как меняется размер кнопок.
4. В Views/ShelterView.xaml добавь четвёртый GradientStop.
5. Измени EndPoint на 0,1 и объясни новое направление перехода.
6. Для одного элемента используй StaticResource, для другого DynamicResource.

## Контрольные вопросы

1. Что хранит ResourceDictionary?
2. Для чего нужен x:Key?
3. Чем ресурс приложения отличается от локального?
4. Что делает MergedDictionaries?
5. Чем StaticResource отличается от DynamicResource?
6. Что делает Brush?
7. Какие кисти ты знаешь?
8. Какие свойства LinearGradientBrush и GradientStop важны?
9. Для чего нужен ImageBrush?
10. Какая кисть закрашивает сплошным цветом?

## Критерий освоения

Вы должны суметь самостоятельно создать новый словарь, подключить его в App.xaml и использовать кисть или стиль в любом UserControl.
