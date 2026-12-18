package sleigh;

import io.vavr.control.Either;
import sleigh.dependencies.Factory;
import sleigh.dependencies.Inventory;
import sleigh.dependencies.WishList;
import sleigh.models.Child;
import sleigh.models.Gift;
import sleigh.models.NonDeliverableGift;
import sleigh.models.Sleigh;

public class Business {
    private final Factory factory;
    private final Inventory inventory;
    private final WishList wishList;

    public Business(Factory factory, Inventory inventory, WishList wishList) {
        this.factory = factory;
        this.inventory = inventory;
        this.wishList = wishList;
    }

    public Sleigh loadGiftsInSleigh(Child... children) {
        var sleigh = new Sleigh();
        for (Child child : children) {
            sleigh.put(child, loadGiftForChild(child));
        }
        return sleigh;
    }
    
    /**
     * Charge le cadeau destiné à un enfant en suivant un pipeline fonctionnel sécurisé :
     * <pre>
     * IdentifyGift -> FindManufacturedGift -> PickUpGift
     * </pre>
     *
     * <p>Le processus est le suivant :</p>
     * <ol>
     *   <li>Identification du cadeau souhaité à partir de la liste de vœux.</li>
     *   <li>Recherche du cadeau fabriqué via l'usine.</li>
     *   <li>Récupération du cadeau dans l'inventaire.</li>
     * </ol>
     *
     * <p>Chaque étape peut échouer. En cas d'échec, le pipeline est court-circuité
     * et un {@link NonDeliverableGift} est retourné dans le {@link Either#left(Object)}.</p>
     *
     * @param child l'enfant pour lequel charger le cadeau
     * @return un {@link Either} contenant :
     * <ul>
     *   <li>{@link Either#right(Object)} avec le {@link Gift} si toutes les étapes réussissent</li>
     *   <li>{@link Either#left(Object)} avec un {@link NonDeliverableGift} si une étape échoue</li>
     * </ul>
     */
    private Either<NonDeliverableGift, Gift> loadGiftForChild(Child child) {
        return wishList.identifyGift(child)
                .flatMap(factory::findManufacturedGift)
                .flatMap(manufacturedGift -> inventory.pickUpGift(manufacturedGift.barCode()));
    }
}