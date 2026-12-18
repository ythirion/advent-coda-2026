package sleigh.dependencies;

import io.vavr.control.Either;
import sleigh.models.Child;
import sleigh.models.Gift;
import sleigh.models.NonDeliverableGift;

import java.util.HashMap;

import static io.vavr.control.Either.left;
import static io.vavr.control.Either.right;

public class WishList extends HashMap<Child, Gift> {
    public Either<NonDeliverableGift, Gift> identifyGift(Child child) {
        return this.containsKey(child)
                ? right(this.get(child))
                : left(new NonDeliverableGift("Child wasn't nice this year!"));
    }
}