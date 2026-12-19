public class Main {

    public static void main(String[] args) {

        Manager manager = new Manager("Анна Смирнова", 101, 80000, 10);
        Manager manager2 = new Manager("Петр Иванов", 102, 75000, 4);
        Developer developer = new Developer("Иван Петров", 102, 60000, "Java");
        Developer developer2 = new Developer("Мария Сидорова", 103, 55000, "Python");
        
        manager.name = "Анита Смирнова";

        Employee [] employes = {new Employee("Сара", 104, 50000),
                                new Employee("Дмитрий", 105, 45000),
                                new Employee("Елена", 106, 48000)};

        employes[0].name = "Зира";
        
        Employee [] employees = {manager, manager2, developer, developer2, employes[0], employes[1], employes[2]};
        for (Employee employee : employees) {
            System.out.println("\nИнформация о сотруднике:");
            employee.Info_Otb();
            System.out.println("Бонус сотрудника: " + employee.calculateBonus());
        }
    }
}
