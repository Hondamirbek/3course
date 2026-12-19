public class Main {
    public static void main(String[] args) {
        
        Apartment apartment = new Apartment(10);
        
        Appliance computer = new Computer("My Computer", 150);
        Appliance tv = new TV("Living Room TV", 100);   
        Appliance refrigerator = new Refrigerator("Kitchen Fridge", 200); 
        
        computer.plugIn();
        refrigerator.plugIn(); 
        tv.plugIn();

        apartment.addAppliance(computer);
        apartment.addAppliance(tv);
        apartment.addAppliance(refrigerator);
        


        System.out.println("Все приборы");
        apartment.showAll();

        System.out.println("Общая потребляемая мощность: " + apartment.calculateTotalPower() + "W");
        System.out.println("Сортировка по мощности:");
        apartment.sortByPower();
        apartment.showAll();

        System.out.println("Приборы с мощностью от 200W до 400W:");
        for (Appliance appliance : apartment.findByPowerRange(200, 400)) {
            System.out.println(appliance.getName() + " (" + appliance.getType() + ") - " + appliance.getPower() + "W");
        }
    }
}
