
public class Apartment {

    private Appliance[] appliancess;
    private int count;

    public Apartment(int capacity) {
        this.appliancess = new Appliance[capacity];
        this.count = 0;
    }

    public void addAppliance(Appliance appliance) {
        if (count < appliancess.length) {
            appliancess[count++] = appliance;
        } else {
            System.out.println("Квартира заполнена, нельзя добавить больше приборов.");
        }
    }
    public int calculateTotalPower() {
        int totalPower = 0;
        for (int i = 0; i < count; i++) {
            if (appliancess[i].isPluggedIn()) {
                totalPower += appliancess[i].getPower();
            }
        }
        return totalPower;
    }

    public void sortByPower() {
        Appliance[] temp = new Appliance[count];
        for (int i = 0; i < count; i++) {
            temp[i] = appliancess[i];
        }
        for(int i = 0; i < temp.length - 1; i++) {
            for(int j = 0; j < temp.length - i - 1; j++) {
                if(temp[j].getPower() > temp[j + 1].getPower()) {
                    Appliance swap = temp[j];
                    temp[j] = temp[j + 1];
                    temp[j + 1] = swap;
                }
            }
        }
        for (int i = 0; i < count; i++) {
            appliancess[i] = temp[i];
        }
    }

    public Appliance[] findByPowerRange(int minPower, int maxPower) {
        Appliance[] result = new Appliance[count];
        int index = 0;
        for (int i = 0; i < count; i++) {
            if (appliancess[i].getPower() >= minPower && appliancess[i].getPower() <= maxPower) {
                result[index++] = appliancess[i];
            }
        }
        Appliance[] finalResult = new Appliance[index];
        System.arraycopy(result, 0, finalResult, 0, index);
        return finalResult;
    }

public void showAll() {
    for (int i = 0; i < appliancess.length; i++) {
        if (appliancess[i] != null) { 
            System.out.println(appliancess[i].getName() + " (" + 
                             appliancess[i].getType() + ") - " + 
                             appliancess[i].getPower() + "W");
        }
    }
}
}
