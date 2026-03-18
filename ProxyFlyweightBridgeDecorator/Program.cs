namespace ProxyFlyweightBridgeDecorator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация паттерна Flyweight ===\n");

            CharacterFactory factory = new CharacterFactory();

            // Создаём символы с повторяющимся внутренним состоянием
            var char1 = factory.GetCharacter('A', "Arial", 12);
            var char2 = factory.GetCharacter('B', "Arial", 12);
            var char3 = factory.GetCharacter('A', "Arial", 12); // Должен вернуть существующий
            var char4 = factory.GetCharacter('A', "Times New Roman", 14); // Новый

            Console.WriteLine($"\nВсего создано уникальных символов: {factory.GetCount()}\n");

            // Отображаем символы с внешним состоянием (координаты)
            char1.Display(10, 20);
            char2.Display(30, 20);
            char3.Display(50, 20); // Использует тот же объект, что и char1
            char4.Display(10, 40);

            Console.WriteLine("\n=== Демонстрация паттерна Proxy ===\n");

            // Создаём прокси для изображений (реальная загрузка произойдёт только при необходимости)
            IImage img1 = new ImageProxy("photo1.jpg");
            IImage img2 = new ImageProxy("photo2.jpg");

            Console.WriteLine("\nИзображения созданы, но ещё не загружены\n");

            // Первое обращение - загрузка произойдёт
            Console.WriteLine("Первая отрисовка img1:");
            img1.Draw();

            Console.WriteLine("\nВторая отрисовка img1 (без повторной загрузки):");
            img1.Draw();

            Console.WriteLine("\nОтрисовка img2:");
            img2.Draw();

            Console.WriteLine("\n=== Демонстрация паттерна Bridge ===\n");

            // Создаём документ с экранным рендерингом
            Document screenDoc = new Document(new ScreenRenderer());
            Page page1 = screenDoc.CreatePage();

            page1.Add(new Rectangle(10, 10, 100, 50, new ScreenRenderer()));
            page1.Add(new Ellipse(150, 30, 40, 20, new ScreenRenderer()));
            page1.Add(new Line(10, 100, 200, 100, new ScreenRenderer()));

            Console.WriteLine("Документ с экранным рендерингом:");
            screenDoc.RenderAll();

            // Создаём документ с печатным рендерингом
            Document printDoc = new Document(new PrintRenderer());
            Page page2 = printDoc.CreatePage();

            page2.Add(new Rectangle(10, 10, 100, 50, new PrintRenderer()));
            page2.Add(new Ellipse(150, 30, 40, 20, new PrintRenderer()));

            Console.WriteLine("\nДокумент с печатным рендерингом:");
            printDoc.RenderAll();

            Console.WriteLine("\n=== Демонстрация паттерна Decorator ===\n");

            // Создаём объекты с декораторами
            IDrawable rectangle = new Rectangle(20, 20, 80, 40, new ScreenRenderer());
            IDrawable rectangleWithBorder = new BorderDecorator(rectangle, 3);
            IDrawable rectangleWithBorderAndShadow = new ShadowDecorator(rectangleWithBorder, 5);
            IDrawable rectangleWithAll = new TransparencyDecorator(rectangleWithBorderAndShadow, 30);

            Console.WriteLine("Обычный прямоугольник:");
            rectangle.Draw();

            Console.WriteLine("\nПрямоугольник с рамкой:");
            rectangleWithBorder.Draw();

            Console.WriteLine("\nПрямоугольник с рамкой и тенью:");
            rectangleWithBorderAndShadow.Draw();

            Console.WriteLine("\nПрямоугольник с рамкой, тенью и прозрачностью:");
            rectangleWithAll.Draw();

            Console.WriteLine("\n\n=== Комбинированный пример: документ с декорированными объектами ===\n");

            Document combinedDoc = new Document(new ScreenRenderer());
            Page combinedPage = combinedDoc.CreatePage();

            // Добавляем изображение через прокси с декораторами
            IImage proxyImage = new ImageProxy("vacation.jpg");
            IDrawable decoratedImage = new BorderDecorator(new ShadowDecorator(proxyImage, 4), 2);
            combinedPage.Add(decoratedImage);

            // Добавляем фигуры с декораторами
            IDrawable rect = new Rectangle(50, 50, 120, 60, new ScreenRenderer());
            IDrawable decoratedRect = new TransparencyDecorator(
                new ShadowDecorator(
                    new BorderDecorator(rect, 2), 3), 20);
            combinedPage.Add(decoratedRect);

            combinedDoc.RenderAll();

            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
