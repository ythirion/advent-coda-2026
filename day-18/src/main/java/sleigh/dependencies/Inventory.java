package sleigh.dependencies;

import io.vavr.control.Either;
import sleigh.models.Gift;
import sleigh.models.NonDeliverableGift;

import java.util.HashMap;

import static io.vavr.control.Either.left;
import static io.vavr.control.Either.right;

public class Inventory extends HashMap<String, Gift> {
    public Either<NonDeliverableGift, Gift> pickUpGift(String barCode) {
        return this.containsKey(barCode)
                ? right(this.get(barCode))
                : left(new NonDeliverableGift("The gift has probably been misplaced by the elves!"));
    }
}