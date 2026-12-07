package workshop;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class TimeFormatter {
    private static final DateTimeFormatter LOG_TIME_FORMAT =
            DateTimeFormatter.ofPattern("HH:mm:ss");

    private TimeFormatter() {
    }

    public static String formatTime(LocalDateTime timestamp) {
        return timestamp.format(LOG_TIME_FORMAT);
    }
}
