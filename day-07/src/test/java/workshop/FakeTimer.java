package workshop;

import java.time.Duration;
import java.time.LocalDateTime;

import static java.lang.System.nanoTime;

public class FakeTimer implements Timer {
    private final LocalDateTime startDateTime;
    private final long startNanoTime;

    public FakeTimer(LocalDateTime startDateTime) {
        this.startDateTime = startDateTime;
        this.startNanoTime = nanoTime();
    }

    @Override
    public LocalDateTime now() {
        long elapsedNanos = nanoTime() - startNanoTime;
        var elapsed = Duration.ofNanos(elapsedNanos);

        return startDateTime.plus(elapsed);
    }
}
