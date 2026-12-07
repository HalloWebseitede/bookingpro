import { ScrollView, View } from "react-native";
import { ThemedText } from "@/components/themed-text";
import { ThemedView } from "@/components/themed-view";
import { useAppTheme } from "@/hooks/use-app-theme";
import { styles } from "@/styles/legal.styles";

/**
 * Impressum. Static German legal content on purpose: this deployment runs for a German
 * audience (TMG/DDG Pflichtangaben). Edit the texts below, not a CMS.
 */
export default function ImpressumScreen() {
  const { colors } = useAppTheme();
  return (
    <ThemedView style={styles.root}>
      <ScrollView contentContainerStyle={styles.content}>
        <ThemedText style={styles.h1}>Impressum</ThemedText>
        <ThemedText style={styles.h2}>Angaben gemäß § 5 DDG</ThemedText>
        <ThemedText style={styles.p}>
          Hallo-Webseite.de{"\n"}
          Enrico Fischer{"\n"}
          Kassel, Deutschland
        </ThemedText>
        <ThemedText style={styles.h2}>Kontakt</ThemedText>
        <ThemedText style={styles.p}>E-Mail: lina@hallo-webseite.de</ThemedText>
        <ThemedText style={[styles.p, { color: colors.muted }]}>
          Umsatzsteuer-Identifikationsnummer und weitere Pflichtangaben werden vor der
          Veröffentlichung ergänzt.
        </ThemedText>
      </ScrollView>
    </ThemedView>
  );
}
