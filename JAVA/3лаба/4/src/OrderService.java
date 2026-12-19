class OrderService {

    public void makeOrder(Cart cart) {
        if (cart.getItems().isEmpty()) {
            System.out.println("Корзина пустая!");
            return;
        }

        System.out.println("Ваш заказ:");

        cart.getItems().forEach((product, count) -> {
            System.out.println(product.getName() + " x " + count);
        });

        System.out.println("Общая сумма: " + cart.getTotal());

        cart.clear();
    }
}