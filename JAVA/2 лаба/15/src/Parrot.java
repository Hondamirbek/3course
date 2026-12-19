class Parrot extends Pet {
    private boolean canTalk; // умеет говорить
    
    public Parrot(String name, int age, String color, boolean canTalk) {
        super(name, age, color);
        this.canTalk = canTalk;
    }
    
    @Override
    public String makeSound() {
        return canTalk ? "Привет! Хорошая погода!" : "Чирик-чирик";
    }
    
    public boolean canTalk() {
        return canTalk;
    }
    
    public void repeat(String phrase) {
        if (canTalk) {
            System.out.println(name + " повторяет: " + phrase);
        } else {
            System.out.println(name + " не умеет говорить, только чирикает");
        }
    }
}