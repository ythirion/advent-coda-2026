package sleigh.models;

import io.vavr.control.Either;

import java.util.HashMap;

public class Sleigh extends HashMap<Child, Either<NonDeliverableGift, Gift>> {
}