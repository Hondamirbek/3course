public enum Season{
    
    WINTER(-5),
    SPRING(7),
    SUMMER(30){
        @Override
        public String getDescription() {
            return "Теплое время года";
        }
    },
    AUTUMN(7);

    private int averageTemp;
    Season(int averageTemp){
        this.averageTemp = averageTemp;
    }

    public int getAverageTemp(){
        return averageTemp;
    }
    public int setAverageTemp(int averageTemp) {
        this.averageTemp = averageTemp;
        return averageTemp;
    }

    public String getDescription(){
        return  "Холодное время года";
    }
}