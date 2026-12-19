public class Manager extends Employee {

    private int teamSize;

    public Manager(String name, int employeeId, double salary, int teamSize) {
        super(name, employeeId, salary);
        this.teamSize = teamSize;
    }

    @Override
    public double calculateBonus() {
        if(teamSize > 5) {
            return salary * 0.1;
        } else {        
        return salary * 0.05;
        }
    }

    @Override
    public void Info_Otb() {
        super.Info_Otb();
        System.out.println("Размер команды: " + teamSize);
    }
}