package workshop;

import org.approvaltests.Approvals;
import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;

import static java.lang.String.join;
import static java.lang.System.lineSeparator;
import static java.lang.Thread.sleep;

class WorkshopTest {
    private static final String TIKO = "Tiko";
    private static final String LUMA = "Luma";
    private static final String BRUM = "Brum";


    private static String eventsToStringFor(Workshop workshop) {
        return join(lineSeparator(),
                workshop.events()
                        .stream()
                        .map(Object::toString)
                        .toList()
        );
    }

    @Test
    void timeline_should_be_in_correct_times_order() throws InterruptedException {
        var workshop = new Workshop(
                new FakeTimer(
                        LocalDateTime.of(2026, 12, 7, 7, 45, 37)
                )
        );

        workshop.login(LUMA);
        sleep(1000);
        workshop.repair(BRUM, "traîneau");
        workshop.login(TIKO);
        sleep(1000);
        workshop.assemble(TIKO, 1, "train");
        workshop.logout(TIKO);

        Approvals.verify(eventsToStringFor(workshop));
    }
}
