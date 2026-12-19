public class Atelier {
    
    public void dressWomen(Clothing[] clothes) {
        System.out.println("\n  Женская одежда");
        for (int i = 0; i < clothes.length; i++) {
            if (clothes[i] instanceof WomenClothing) {
                if(clothes[i].getSize() != Size.XXS) {
                    ((WomenClothing) clothes[i]).dressWomen();
                }
            }
        }
    }
    
    public void dressMan(Clothing[] clothes) {
        System.out.println("\n  Мужская одежда");
        for (int i = 0; i < clothes.length; i++) {
            if (clothes[i] instanceof MenClothing) {
                if(clothes[i].getSize() != Size.XXS) {
                    ((MenClothing) clothes[i]).dressMan();
                }
            }
        }
    }
    
    public void dressKid(Clothing[] clothes) {
        System.out.println("\n  Детская одежда");
        for (int i = 0; i < clothes.length; i++) {
            if (clothes[i] instanceof Kid_clothes) {
                if(clothes[i].getSize() == Size.XXS) {
                    ((Kid_clothes) clothes[i]).dressKid();
                }
            }
        }
    }
    
    public static void main(String[] args) {

        Clothing[] clothes = new Clothing[20];
    
        clothes[0] = new Tshirt(Size.XS, 1500, "Белый");
        clothes[1] = new Tshirt(Size.M, 1800, "Черный");
        clothes[2] = new Pants(Size.S, 2500, "Синий");
        clothes[3] = new Pants(Size.L, 2800, "Коричневый");
        clothes[4] = new Dress(Size.XXS, 2000, "Розовый");
        clothes[5] = new Dress(Size.XS, 2200, "Красный");
        clothes[6] = new Tie(Size.M, 900, "Полосатый");
        clothes[7] = new Tie(Size.L, 1100, "Черный");
        clothes[8] = new Tie(Size.XXS, 1200, "Голубой");
        clothes[9] = new Pants(Size.XXS, 1300, "Розовый");
        
        Size size = Size.XXS;
        size.setSize(33);

        Atelier atelier = new Atelier();
        atelier.dressWomen(clothes);
        atelier.dressMan(clothes);
        atelier.dressKid(clothes);

    }
}