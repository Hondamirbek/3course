public class Tool{

    public void use(){
        System.out.println("Using the tool.");
    }
    public void main(String[] args) {
        Tool[] tools = {new Hammer(), new Screwdriver(), new Wrench()};
        
        for (Tool tool : tools) {
            tool.use();
        }
    }
}
