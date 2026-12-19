class CartService {
    private Cart cart = new Cart();

    public void add(Product product, int amount) {
        cart.add(product, amount);
        System.out.println("Добавлено в корзину");
    }

    public void show() {
        cart.show();
    }

    public Cart getCart() {
        return cart;
    }
}