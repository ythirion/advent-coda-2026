package sleigh;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import sleigh.dependencies.Factory;
import sleigh.dependencies.Inventory;
import sleigh.dependencies.WishList;
import sleigh.models.Child;
import sleigh.models.Gift;
import sleigh.models.ManufacturedGift;
import sleigh.models.NonDeliverableGift;

import static org.assertj.vavr.api.VavrAssertions.assertThat;

class BusinessTests {
    private Factory factory;
    private Inventory inventory;
    private WishList wishList;
    private Child john;
    private Gift toy;
    private ManufacturedGift manufacturedGift;
    private Business business;

    @BeforeEach
    void setup() {
        factory = new Factory();
        inventory = new Inventory();
        wishList = new WishList();

        john = new Child("John");
        toy = new Gift("Toy");
        manufacturedGift = new ManufacturedGift("123");
        business = new Business(factory, inventory, wishList);
    }

    @Test
    void gift_should_be_loaded_into_sleigh() {
        wishList.put(john, toy);
        factory.put(toy, manufacturedGift);
        inventory.put("123", toy);

        var sleigh = business.loadGiftsInSleigh(john);

        assertThat(sleigh.get(john))
                .containsOnRight(toy);
    }

    @Test
    void gift_should_not_be_loaded_if_child_not_on_wishlist() {
        assertThat(business.loadGiftsInSleigh(john).get(john))
                .containsOnLeft(new NonDeliverableGift("Child wasn't nice this year!"));
    }

    @Test
    void gift_should_not_be_loaded_if_not_manufactured() {
        wishList.put(john, toy);
        assertThat(business.loadGiftsInSleigh(john).get(john))
                .containsOnLeft(new NonDeliverableGift("Gift wasn't manufactured!"));
    }

    @Test
    void gift_should_not_be_loaded_if_misplaced() {
        wishList.put(john, toy);
        factory.put(toy, manufacturedGift);

        assertThat(business.loadGiftsInSleigh(john).get(john))
                .containsOnLeft(new NonDeliverableGift("The gift has probably been misplaced by the elves!"));
    }
}
