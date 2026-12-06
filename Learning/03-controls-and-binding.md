# Занятие 3. Элементы управления и привязка данных

## Цель

Понять, как WPF получает пользовательский ввод и как отображает коллекцию объектов.

## Основные элементы

В проекте используются:

- TextBlock — отображает текст без редактирования.
- TextBox — принимает обычный текст.
- PasswordBox — принимает пароль и скрывает вводимые символы.
- Button — запускает действие при нажатии.
- ComboBox — позволяет выбрать один вариант.
- ListBox — показывает коллекцию и позволяет выбрать элемент.
- Border — визуально группирует содержимое рамкой.

Выбирайте элемент по задаче: не используйте TextBox там, где пользователь должен только читать текст.

## ItemsSource и DataTemplate

ListBox может получать список объектов через ItemsSource. Например, список животных получает коллекцию из AnimalStore.

~~~xml
<ListBox x:Name="AnimalsList">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <StackPanel>
                <TextBlock Text="{Binding Name}"/>
                <TextBlock Text="{Binding Number}"/>
                <TextBlock Text="{Binding Details}"/>
            </StackPanel>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>
~~~

DataTemplate описывает, как должен выглядеть один объект коллекции.

## Binding

Binding связывает свойство элемента интерфейса со свойством объекта данных. В примере Binding Name означает: взять свойство Name у текущего объекта, который отображает этот шаблон.

В C# коде коллекция назначается так:

~~~csharp
ShelterPage.AnimalsList.ItemsSource = animals;
~~~

WPF перебирает элементы коллекции и создаёт для каждого шаблона DataTemplate.

DisplayMemberPath — сокращённый способ указать, какое свойство показывать в простом списке. В проекте ComboBox для животных использует DisplayMemberPath="DisplayName".

## SelectedItem

SelectedItem содержит выбранный объект, а не только отображаемую строку.

~~~csharp
if (ShelterPage.AnimalsList.SelectedItem is not AnimalItem animal)
    return;
~~~

Здесь проверяется тип выбранного объекта и одновременно создаётся переменная animal. Если элемент не выбран или тип не совпал, метод завершится.

## Практика

1. Открой Views/ShelterView.xaml и найди ListBox с именем AnimalsList.
2. Найди DataTemplate и объясни, что показывает каждый TextBlock.
3. Добавь в шаблон строку с породой.
4. Найди метод RefreshAnimalList в MainWindow.Animals.cs.
5. Объясни, почему ему передают коллекцию, а не отдельное животное.
6. Добавь в фильтр ещё один критерий только после того, как поймёшь существующие.

## Контрольные вопросы

1. Чем TextBlock отличается от TextBox?
2. Для чего нужен ItemsSource?
3. Что описывает DataTemplate?
4. Что делает Binding?
5. Что возвращает SelectedItem?
6. Чем DisplayMemberPath отличается от DataTemplate?

## Критерий освоения

Вы должны уметь показать путь данных: объект AnimalItem → коллекция → ItemsSource → DataTemplate → видимая строка списка.
