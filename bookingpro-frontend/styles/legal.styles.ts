import { StyleSheet } from "react-native";

/** Legal pages (Impressum, Datenschutz): one-column document layout. */
export const styles = StyleSheet.create({
  root: { flex: 1 },
  content: { padding: 24, gap: 8, maxWidth: 720, alignSelf: "center", width: "100%" },
  h1: { fontSize: 28, fontWeight: "700", marginBottom: 8 },
  h2: { fontSize: 18, fontWeight: "700", marginTop: 16 },
  p: { fontSize: 14, lineHeight: 22 },
});
