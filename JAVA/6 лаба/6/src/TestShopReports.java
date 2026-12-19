import java.util.*;

public class TestShopReports {

    public static void main(String[] args) {

        // ── Тестовые данные: склад товаров ──────────────────────────────
        List<Product> stock = new ArrayList<>(Arrays.asList(
                new Product("Ноутбук Pro 15\"",  "Электроника",  75000, 50000, 120, "MAY"),
                new Product("Смартфон X12",      "Электроника",  35000, 22000, 150, "MAY"),
                new Product("Наушники Air",      "Электроника",  12000,  7000, 140, "MAY"),
                new Product("Джинсы Classic",    "Одежда",        3500,  1500, 160, "MAY"),
                new Product("Куртка Winter",     "Одежда",        8900,  4200, 150, "MAY"),
                new Product("Кроссовки RunFast", "Спорт",         6500,  3000, 120, "MAY"),
                new Product("Велосипед Trail",   "Спорт",        25000, 15000,  70, "MAY"),
                new Product("Философия Java",    "Книги",         1200,   400, 200, "MAY"),
                new Product("Java 8 Шилдт",     "Книги",         1100,   380,  30, "MAY"),
                new Product("Горшок для цветов","Дом и сад",      800,   300,  60, "MAY"),
                new Product("LED Лампа",        "Электроника",   2200,  1100,  40, "APR"),
                new Product("Футболка Base",    "Одежда",        1800,   700,  90, "APR")
        ));

        // ── Тестовые данные: заказы ──────────────────────────────────────
        List<Order> orders = new ArrayList<>(Arrays.asList(
                // МАЙ — выполненные
                new Order(stock.get(0), 30, "MAY", "COMPLETED"),
                new Order(stock.get(0), 25, "MAY", "COMPLETED"),  // Ноутбук: итого 55
                new Order(stock.get(1), 40, "MAY", "COMPLETED"),  // Смартфон
                new Order(stock.get(2), 50, "MAY", "COMPLETED"),  // Наушники
                new Order(stock.get(3), 45, "MAY", "COMPLETED"),  // Джинсы
                new Order(stock.get(4), 20, "MAY", "COMPLETED"),  // Куртка
                new Order(stock.get(5), 60, "MAY", "COMPLETED"),  // Кроссовки
                new Order(stock.get(6), 10, "MAY", "COMPLETED"),  // Велосипед
                new Order(stock.get(7), 80, "MAY", "COMPLETED"),  // Философия Java
                new Order(stock.get(8), 35, "MAY", "COMPLETED"),
                new Order(stock.get(9), 15, "MAY", "COMPLETED"),
                // МАЙ — отменённые
                new Order(stock.get(1), 5,  "MAY", "CANCELLED"),
                new Order(stock.get(3), 3,  "MAY", "CANCELLED"),
                // АПРЕЛЬ — для годовой прибыли
                new Order(stock.get(0), 80, "APR", "COMPLETED"),
                new Order(stock.get(1), 90, "APR", "COMPLETED"),
                new Order(stock.get(2), 70, "APR", "COMPLETED"),
                new Order(stock.get(4), 40, "APR", "COMPLETED"),
                new Order(stock.get(6), 15, "APR", "COMPLETED")
        ));

        System.out.println("╔══════════════════════════════════════════════════════╗");
        System.out.println("║     ШопАдмин — Параллельные отчёты (parallelStream)  ║");
        System.out.println("╚══════════════════════════════════════════════════════╝\n");

        // ── Отчёт 1 ─────────────────────────────────────────────────────
        System.out.println("📦  ОТЧЁТ 1: Поступления за май (по категориям)");
        System.out.println("─".repeat(52));
        Map<String, Integer> report1 = ShopReports.report1_ArrivalsThisMonth(stock, "MAY");
        report1.entrySet().stream()
                .sorted(Map.Entry.<String, Integer>comparingByValue().reversed())
                .forEach(e -> System.out.printf("  %-18s %d шт.%n", e.getKey() + ":", e.getValue()));
        int totalArrived = report1.values().stream().mapToInt(Integer::intValue).sum();
        System.out.println("  ──────────────────────────────────");
        System.out.println("  Итого поступило:   " + totalArrived + " шт.\n");

        // ── Отчёт 2 ─────────────────────────────────────────────────────
        System.out.println("🏆  ОТЧЁТ 2: Самый продаваемый товар (май)");
        System.out.println("─".repeat(52));
        String bestSeller = ShopReports.report2_BestSellerOfMonth(orders, "MAY");
        System.out.println("  Лидер месяца: " + bestSeller + "\n");

        // ── Отчёт 3 ─────────────────────────────────────────────────────
        System.out.println("💰  ОТЧЁТ 3: Самый прибыльный товар года");
        System.out.println("─".repeat(52));
        String mostProfitable = ShopReports.report3_MostProfitableOfYear(orders);
        System.out.println("  Лидер года: " + mostProfitable + "\n");

        // ── Отчёт 4 ─────────────────────────────────────────────────────
        System.out.println("📊  ОТЧЁТ 4: Продажи за май по категориям");
        System.out.println("─".repeat(52));
        System.out.printf("  %-18s %8s  %12s%n", "Категория", "Заказов", "Выручка");
        System.out.println("  " + "─".repeat(42));
        Map<String, DoubleSummaryStatistics> report4 =
                ShopReports.report4_MonthlySalesByCategory(orders, "MAY");
        report4.entrySet().stream()
                .sorted((a, b) -> Double.compare(b.getValue().getSum(), a.getValue().getSum()))
                .forEach(e -> System.out.printf(
                        "  %-18s %8d  %,12.0f руб.%n",
                        e.getKey(),
                        e.getValue().getCount(),
                        e.getValue().getSum()
                ));
        double totalRevenue = report4.values().stream()
                .mapToDouble(DoubleSummaryStatistics::getSum).sum();
        long totalOrders = report4.values().stream()
                .mapToLong(DoubleSummaryStatistics::getCount).sum();
        System.out.println("  " + "─".repeat(42));
        System.out.printf("  %-18s %8d  %,12.0f руб.%n%n",
                "ИТОГО:", totalOrders, totalRevenue);

        System.out.println("✅  Все отчёты сформированы с использованием parallelStream()");
    }
}