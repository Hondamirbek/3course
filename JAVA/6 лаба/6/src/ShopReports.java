import java.util.*;
import java.util.stream.*;

public class ShopReports {

    // ─────────────────────────────────────────────────────────────
    // Отчёт 1: Поступления за месяц (параллельный стрим)
    // ─────────────────────────────────────────────────────────────
    public static Map<String, Integer> report1_ArrivalsThisMonth(
            List<Product> stock, String month) {

        // Используем parallelStream + groupingByConcurrent (потокобезопасен)
        Map<String, Integer> arrivals = stock.parallelStream()
                .filter(p -> p.getArrivalMonth().equalsIgnoreCase(month))
                .collect(Collectors.groupingByConcurrent(
                        Product::getCategory,
                        Collectors.summingInt(Product::getQuantity)
                ));
        return arrivals;
    }

    // ─────────────────────────────────────────────────────────────
    // Отчёт 2: Самый продаваемый товар за месяц (параллельный стрим)
    // ─────────────────────────────────────────────────────────────
    public static String report2_BestSellerOfMonth(
            List<Order> orders, String month) {

        // Группируем по названию товара, суммируем количество
        Map<String, Integer> salesByProduct = orders.parallelStream()
                .filter(o -> o.getMonth().equalsIgnoreCase(month))
                .collect(Collectors.groupingByConcurrent(
                        o -> o.getProduct().getName(),
                        Collectors.summingInt(Order::getQty)
                ));

        // Ищем максимум
        return salesByProduct.entrySet().stream()
                .max(Map.Entry.comparingByValue())
                .map(e -> e.getKey() + " (" + e.getValue() + " шт.)")
                .orElse("Нет данных");
    }

    // ─────────────────────────────────────────────────────────────
    // Отчёт 3: Самый прибыльный товар года (параллельный стрим)
    // ─────────────────────────────────────────────────────────────
    public static String report3_MostProfitableOfYear(List<Order> orders) {

        // Прибыль = (цена - себестоимость) * количество
        Map<String, Double> profitByProduct = orders.parallelStream()
                .collect(Collectors.groupingByConcurrent(
                        o -> o.getProduct().getName(),
                        Collectors.summingDouble(
                                o -> (o.getProduct().getPrice() - o.getProduct().getCostPrice())
                                        * o.getQty()
                        )
                ));

        return profitByProduct.entrySet().stream()
                .max(Map.Entry.comparingByValue())
                .map(e -> e.getKey() + " (прибыль: " + String.format("%.0f", e.getValue()) + " руб.)")
                .orElse("Нет данных");
    }

    // ─────────────────────────────────────────────────────────────
    // Отчёт 4: Продажи за месяц по категориям (параллельный стрим)
    // ─────────────────────────────────────────────────────────────
    public static Map<String, DoubleSummaryStatistics> report4_MonthlySalesByCategory(
            List<Order> orders, String month) {

        // Статистика: count = число заказов, sum = выручка по категории
        Map<String, DoubleSummaryStatistics> stats = orders.parallelStream()
                .filter(o -> o.getMonth().equalsIgnoreCase(month)
                        && o.getStatus().equalsIgnoreCase("COMPLETED"))
                .collect(Collectors.groupingByConcurrent(
                        o -> o.getProduct().getCategory(),
                        Collectors.summarizingDouble(
                                o -> o.getProduct().getPrice() * o.getQty()
                        )
                ));
        return stats;
    }
}