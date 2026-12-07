import { ScrollView, View } from "react-native";
import { ThemedText } from "@/components/themed-text";
import { ThemedView } from "@/components/themed-view";
import { useAppTheme } from "@/hooks/use-app-theme";
import { styles } from "@/styles/legal.styles";

/**
 * Datenschutzerklärung. Static German content (Art. 13 DSGVO Informationspflichten) for the
 * BookingPro deployment of Hallo-Webseite.de. Covers what the platform itself stores; the
 * restaurant's own SMTP provider must be disclosed by the operator once configured.
 */
export default function DatenschutzScreen() {
  const { colors } = useAppTheme();
  return (
    <ThemedView style={styles.root}>
      <ScrollView contentContainerStyle={styles.content}>
        <ThemedText style={styles.h1}>Datenschutzerklärung</ThemedText>
        <ThemedText style={styles.h2}>1. Verantwortlicher</ThemedText>
        <ThemedText style={styles.p}>
          Hallo-Webseite.de, Enrico Fischer, Kassel, Deutschland. E-Mail: lina@hallo-webseite.de
        </ThemedText>
        <ThemedText style={styles.h2}>2. Buchungsdaten</ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Für eine Reservierung benötigen wir Name und E-Mail-Adresse sowie Angaben zu Datum,
          Uhrzeit, Personenzahl und etwaigen Sonderwünschen. Diese Daten werden ausschließlich
          zur Bearbeitung Ihrer Reservierung verarbeitet (Art. 6 Abs. 1 lit. b DSGVO) und auf
          unserem eigenen Server in der EU gespeichert. Eine Buchung ist ohne Kundenkonto und
          ohne Angabe einer Telefonnummer möglich.
        </ThemedText>
        <ThemedText style={styles.h2}>3. Speicherdauer und Löschung</ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Reservierungsdaten werden gelöscht, sobald sie für den Buchungsvorgang und etwaige
          gesetzliche Aufbewahrungsfristen nicht mehr benötigt werden.
        </ThemedText>
        <ThemedText style={styles.h2}>4. E-Mail-Versand</ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Buchungsbestätigungen versenden wir per E-Mail über einen SMTP-Dienst. Der Einsatz
          eines bestimmten Versanddienstes wird hier ergänzt, sobald dieser feststeht.
        </ThemedText>
        <ThemedText style={styles.h2}>5. Cookies und lokale Speicherung</ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Diese Website verwendet technische Notwendigkeit: Sprachwahl und Sitzungsinformationen
          werden in verschlüsselten Cookies bzw. im lokalen Speicher abgelegt. Kein Tracking,
          keine Analyse-Dienste von Drittanbietern.
        </ThemedText>
        <ThemedText style={styles.h2}>6. Ihre Rechte</ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Sie haben das Recht auf Auskunft, Berichtigung, Löschung, Einschränkung der
          Verarbeitung, Datenübertragbarkeit und Widerspruch (Art. 15 ff. DSGVO) sowie das Recht,
          sich bei einer Aufsichtsbehörde zu beschweren.
        </ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Stand: Dezember 2026
        </ThemedText>
      </ScrollView>
    </ThemedView>
  );
}
