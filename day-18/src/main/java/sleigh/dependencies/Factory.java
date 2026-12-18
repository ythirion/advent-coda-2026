package sleigh.dependencies;

import io.vavr.control.Either;
import sleigh.models.Gift;
import sleigh.models.ManufacturedGift;
import sleigh.models.NonDeliverableGift;

import java.util.HashMap;

import static io.vavr.control.Either.left;
import static io.vavr.control.Either.right;

public class Factory extends HashMap<Gift, ManufacturedGift> {
    public Either<NonDeliverableGift, ManufacturedGift> findManufacturedGift(Gift gift) {
        return this.containsKey(gift)
                ? right(this.get(gift))
                : left(new NonDeliverableGift("Gift wasn't manufactured!"));
    }
}