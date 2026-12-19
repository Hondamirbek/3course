public class Developer extends Employee {

    private String programmingLanguage;

    public Developer(String name, int employeeId, double salary, String programmingLanguage) {
        super(name, employeeId, salary);
        this.programmingLanguage = programmingLanguage;
    }

    @Override
    public double calculateBonus() {
        if(programmingLanguage.equalsIgnoreCase("Java")) {
            return salary * 0.15;
        } else {        
        return salary * 0.1;
        }
    }

    @Override
    public void Info_Otb() {
        super.Info_Otb();
        System.out.println("Язык программирования: " + programmingLanguage);
    }
}   
