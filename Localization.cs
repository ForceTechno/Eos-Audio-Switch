using System;
using System.Collections.Generic;
using System.Globalization;

namespace EAS
{
    public sealed class LanguageOption
    {
        public string Code { get; private set; }
        public string DisplayName { get; private set; }

        public LanguageOption(string code, string displayName)
        {
            Code = code;
            DisplayName = displayName;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public static class Localization
    {
        private static string _currentLanguage = DetectSystemLanguage();

        public static readonly LanguageOption[] SupportedLanguages = new LanguageOption[]
        {
            new LanguageOption("en", "English"),
            new LanguageOption("de", "Deutsch"),
            new LanguageOption("fr", "Français"),
            new LanguageOption("es", "Español"),
            new LanguageOption("it", "Italiano"),
            new LanguageOption("pt", "Português"),
            new LanguageOption("pl", "Polski"),
            new LanguageOption("nl", "Nederlands")
        };

        private static readonly Dictionary<string, Dictionary<string, string>> Strings = BuildStrings();

        public static string CurrentLanguage
        {
            get { return _currentLanguage; }
            set
            {
                if (IsSupported(value))
                {
                    _currentLanguage = value.ToLowerInvariant();
                }
                else
                {
                    _currentLanguage = "en";
                }
            }
        }

        public static bool IsSupported(string code)
        {
            if (string.IsNullOrEmpty(code)) return false;
            string lower = code.ToLowerInvariant();
            for (int i = 0; i < SupportedLanguages.Length; i++)
            {
                if (SupportedLanguages[i].Code == lower) return true;
            }
            return false;
        }

        public static string DetectSystemLanguage()
        {
            try
            {
                string iso = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
                if (IsSupported(iso)) return iso;
            }
            catch
            {
            }
            return "en";
        }

        public static string Get(string key)
        {
            Dictionary<string, string> dict;
            if (Strings.TryGetValue(_currentLanguage, out dict))
            {
                string val;
                if (dict.TryGetValue(key, out val)) return val;
            }

            Dictionary<string, string> fallback;
            if (Strings.TryGetValue("en", out fallback))
            {
                string val;
                if (fallback.TryGetValue(key, out val)) return val;
            }

            return key;
        }

        private static Dictionary<string, Dictionary<string, string>> BuildStrings()
        {
            Dictionary<string, Dictionary<string, string>> all =
                new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

            all["en"] = new Dictionary<string, string>
            {
                { "OutputSection", "AUDIO OUTPUT" },
                { "InputSection", "AUDIO INPUT" },
                { "SwitchBtn", "Switch" },
                { "ClearBtn", "Clear" },
                { "RefreshBtn", "Refresh" },
                { "HotkeyLabel", "Hotkey:" },
                { "HotkeyNotSet", "Not set" },
                { "HotkeyPress", "Press key combination..." },
                { "HotkeyInUse", "Could not register hotkey (already in use?)." },
                { "HotkeyDuplicate", "Same hotkey as audio output." },
                { "SyncCheck", "Switch input and output simultaneously" },
                { "SyncHint", "Switched together with the audio output hotkey." },
                { "SyncHelpTitle", "Switch input and output simultaneously" },
                { "SyncHelpBody", "When UNCHECKED:\nAudio output and audio input are switched separately using their own hotkeys.\n\nWhen CHECKED:\nThe audio output hotkey switches BOTH audio output and audio input at the same time. The separate audio input hotkey is disabled in this mode." },
                { "StartWithWindows", "Start with Windows" },
                { "CloseToTray", "Close to system tray" },
                { "LanguageLabel", "Language:" },
                { "Ready", "Ready" },
                { "Refreshed", "Device list refreshed." },
                { "OutHkSaved", "Audio output hotkey saved." },
                { "InHkSaved", "Audio input hotkey saved." },
                { "StartupOn", "Start with Windows enabled." },
                { "StartupOff", "Start with Windows disabled." },
                { "StartupError", "Could not update startup setting." },
                { "TrayOn", "Closing EAS minimizes it to the system tray." },
                { "TrayOff", "Closing EAS exits the application." },
                { "NoOutput", "No active output" },
                { "NoInput", "No active input" },
                { "NoOutputsError", "No active audio outputs found." },
                { "NoInputsError", "No active audio inputs found." },
                { "UnknownDevice", "Unknown device" },
                { "DevicesZero", "(0 devices)" },
                { "StatusOutput", "Output: " },
                { "StatusInput", "Input: " },
                { "Error", "Error" },
                { "TrayOpen", "Open EAS" },
                { "TraySwitchOut", "Switch audio output" },
                { "TraySwitchIn", "Switch audio input" },
                { "TrayExit", "Exit" },
                { "BalloonOutTitle", "EAS – Audio Output" },
                { "BalloonInTitle", "EAS – Audio Input" },
                { "BalloonBothTitle", "EAS – Output & Input switched" },
                { "ListOutputs", "Active audio outputs" },
                { "ListInputs", "Active audio inputs" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Shift" },
                { "ModWin", "Win" },
                { "KeySpace", "Space" },
                { "KeyDelete", "Del" },
                { "KeyInsert", "Ins" },
                { "KeyHome", "Home" },
                { "KeyEnd", "End" },
                { "KeyPgUp", "PgUp" },
                { "KeyPgDn", "PgDn" }
            };

            all["de"] = new Dictionary<string, string>
            {
                { "OutputSection", "AUDIOAUSGANG" },
                { "InputSection", "AUDIOEINGANG" },
                { "SwitchBtn", "Wechseln" },
                { "ClearBtn", "Löschen" },
                { "RefreshBtn", "Aktualisieren" },
                { "HotkeyLabel", "Hotkey:" },
                { "HotkeyNotSet", "Nicht festgelegt" },
                { "HotkeyPress", "Tastenkombination drücken..." },
                { "HotkeyInUse", "Hotkey konnte nicht registriert werden (bereits belegt?)." },
                { "HotkeyDuplicate", "Gleicher Hotkey wie Audioausgang." },
                { "SyncCheck", "Eingang und Ausgang gleichzeitig switchen" },
                { "SyncHint", "Wird über den Hotkey für Audioausgang mitgewechselt." },
                { "SyncHelpTitle", "Eingang und Ausgang gleichzeitig switchen" },
                { "SyncHelpBody", "Wenn NICHT angehakt:\nAudioausgang und Audioeingang werden separat über ihren jeweiligen Hotkey gewechselt.\n\nWenn ANGEHAKT:\nDer Hotkey für den Audioausgang wechselt Audioausgang UND Audioeingang gleichzeitig. Der separate Hotkey für den Audioeingang wird in diesem Modus deaktiviert." },
                { "StartWithWindows", "Start mit Windows" },
                { "CloseToTray", "Schließen in Taskleiste" },
                { "LanguageLabel", "Sprache:" },
                { "Ready", "Bereit" },
                { "Refreshed", "Geräteliste aktualisiert." },
                { "OutHkSaved", "Hotkey für Audioausgang gespeichert." },
                { "InHkSaved", "Hotkey für Audioeingang gespeichert." },
                { "StartupOn", "Autostart mit Windows aktiviert." },
                { "StartupOff", "Autostart mit Windows deaktiviert." },
                { "StartupError", "Autostart konnte nicht geändert werden." },
                { "TrayOn", "Beim Schließen wird EAS in den Infobereich minimiert." },
                { "TrayOff", "Beim Schließen wird EAS vollständig beendet." },
                { "NoOutput", "Kein aktiver Ausgang" },
                { "NoInput", "Kein aktiver Eingang" },
                { "NoOutputsError", "Keine aktiven Audioausgänge gefunden." },
                { "NoInputsError", "Keine aktiven Audioeingänge gefunden." },
                { "UnknownDevice", "Unbekanntes Gerät" },
                { "DevicesZero", "(0 Geräte)" },
                { "StatusOutput", "Ausgang: " },
                { "StatusInput", "Eingang: " },
                { "Error", "Fehler" },
                { "TrayOpen", "EAS öffnen" },
                { "TraySwitchOut", "Audioausgang wechseln" },
                { "TraySwitchIn", "Audioeingang wechseln" },
                { "TrayExit", "Beenden" },
                { "BalloonOutTitle", "EAS – Audioausgang" },
                { "BalloonInTitle", "EAS – Audioeingang" },
                { "BalloonBothTitle", "EAS – Ausgang & Eingang gewechselt" },
                { "ListOutputs", "Aktive Audioausgänge" },
                { "ListInputs", "Aktive Audioeingänge" },
                { "ModCtrl", "Strg" },
                { "ModAlt", "Alt" },
                { "ModShift", "Umschalt" },
                { "ModWin", "Win" },
                { "KeySpace", "Leertaste" },
                { "KeyDelete", "Entf" },
                { "KeyInsert", "Einfg" },
                { "KeyHome", "Pos1" },
                { "KeyEnd", "Ende" },
                { "KeyPgUp", "Bild↑" },
                { "KeyPgDn", "Bild↓" }
            };

            all["fr"] = new Dictionary<string, string>
            {
                { "OutputSection", "SORTIE AUDIO" },
                { "InputSection", "ENTRÉE AUDIO" },
                { "SwitchBtn", "Basculer" },
                { "ClearBtn", "Effacer" },
                { "RefreshBtn", "Actualiser" },
                { "HotkeyLabel", "Raccourci :" },
                { "HotkeyNotSet", "Non défini" },
                { "HotkeyPress", "Appuyez sur une combinaison..." },
                { "HotkeyInUse", "Impossible d'enregistrer le raccourci (déjà utilisé ?)." },
                { "HotkeyDuplicate", "Même raccourci que la sortie audio." },
                { "SyncCheck", "Basculer entrée et sortie simultanément" },
                { "SyncHint", "Basculé avec le raccourci de la sortie audio." },
                { "SyncHelpTitle", "Basculer entrée et sortie simultanément" },
                { "SyncHelpBody", "Si DÉCOCHÉ :\nLa sortie et l'entrée audio sont basculées séparément avec leurs propres raccourcis.\n\nSi COCHÉ :\nLe raccourci de la sortie audio bascule à la fois la sortie ET l'entrée audio. Le raccourci séparé pour l'entrée est désactivé dans ce mode." },
                { "StartWithWindows", "Démarrer avec Windows" },
                { "CloseToTray", "Fermer dans la barre des tâches" },
                { "LanguageLabel", "Langue :" },
                { "Ready", "Prêt" },
                { "Refreshed", "Liste des périphériques actualisée." },
                { "OutHkSaved", "Raccourci de sortie audio enregistré." },
                { "InHkSaved", "Raccourci d'entrée audio enregistré." },
                { "StartupOn", "Démarrage avec Windows activé." },
                { "StartupOff", "Démarrage avec Windows désactivé." },
                { "StartupError", "Impossible de modifier le démarrage." },
                { "TrayOn", "La fermeture réduit EAS dans la zone de notification." },
                { "TrayOff", "La fermeture quitte complètement EAS." },
                { "NoOutput", "Aucune sortie active" },
                { "NoInput", "Aucune entrée active" },
                { "NoOutputsError", "Aucune sortie audio active trouvée." },
                { "NoInputsError", "Aucune entrée audio active trouvée." },
                { "UnknownDevice", "Périphérique inconnu" },
                { "DevicesZero", "(0 périphérique)" },
                { "StatusOutput", "Sortie : " },
                { "StatusInput", "Entrée : " },
                { "Error", "Erreur" },
                { "TrayOpen", "Ouvrir EAS" },
                { "TraySwitchOut", "Basculer la sortie audio" },
                { "TraySwitchIn", "Basculer l'entrée audio" },
                { "TrayExit", "Quitter" },
                { "BalloonOutTitle", "EAS – Sortie audio" },
                { "BalloonInTitle", "EAS – Entrée audio" },
                { "BalloonBothTitle", "EAS – Sortie et entrée basculées" },
                { "ListOutputs", "Sorties audio actives" },
                { "ListInputs", "Entrées audio actives" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Maj" },
                { "ModWin", "Win" },
                { "KeySpace", "Espace" },
                { "KeyDelete", "Suppr" },
                { "KeyInsert", "Inser" },
                { "KeyHome", "Début" },
                { "KeyEnd", "Fin" },
                { "KeyPgUp", "PgPréc" },
                { "KeyPgDn", "PgSuiv" }
            };

            all["es"] = new Dictionary<string, string>
            {
                { "OutputSection", "SALIDA DE AUDIO" },
                { "InputSection", "ENTRADA DE AUDIO" },
                { "SwitchBtn", "Cambiar" },
                { "ClearBtn", "Borrar" },
                { "RefreshBtn", "Actualizar" },
                { "HotkeyLabel", "Atajo:" },
                { "HotkeyNotSet", "No establecido" },
                { "HotkeyPress", "Pulsa una combinación..." },
                { "HotkeyInUse", "No se pudo registrar el atajo (¿ya en uso?)." },
                { "HotkeyDuplicate", "Mismo atajo que la salida de audio." },
                { "SyncCheck", "Cambiar entrada y salida a la vez" },
                { "SyncHint", "Se cambia con el atajo de salida de audio." },
                { "SyncHelpTitle", "Cambiar entrada y salida a la vez" },
                { "SyncHelpBody", "Si NO está marcado:\nLa salida y la entrada de audio se cambian por separado con sus propios atajos.\n\nSi ESTÁ marcado:\nEl atajo de salida de audio cambia tanto la salida COMO la entrada al mismo tiempo. El atajo separado de entrada se desactiva en este modo." },
                { "StartWithWindows", "Iniciar con Windows" },
                { "CloseToTray", "Cerrar en la bandeja del sistema" },
                { "LanguageLabel", "Idioma:" },
                { "Ready", "Listo" },
                { "Refreshed", "Lista de dispositivos actualizada." },
                { "OutHkSaved", "Atajo de salida de audio guardado." },
                { "InHkSaved", "Atajo de entrada de audio guardado." },
                { "StartupOn", "Inicio con Windows activado." },
                { "StartupOff", "Inicio con Windows desactivado." },
                { "StartupError", "No se pudo cambiar el inicio automático." },
                { "TrayOn", "Al cerrar, EAS se minimiza en la bandeja." },
                { "TrayOff", "Al cerrar, EAS se cierra por completo." },
                { "NoOutput", "Sin salida activa" },
                { "NoInput", "Sin entrada activa" },
                { "NoOutputsError", "No se encontraron salidas de audio activas." },
                { "NoInputsError", "No se encontraron entradas de audio activas." },
                { "UnknownDevice", "Dispositivo desconocido" },
                { "DevicesZero", "(0 dispositivos)" },
                { "StatusOutput", "Salida: " },
                { "StatusInput", "Entrada: " },
                { "Error", "Error" },
                { "TrayOpen", "Abrir EAS" },
                { "TraySwitchOut", "Cambiar salida de audio" },
                { "TraySwitchIn", "Cambiar entrada de audio" },
                { "TrayExit", "Salir" },
                { "BalloonOutTitle", "EAS – Salida de audio" },
                { "BalloonInTitle", "EAS – Entrada de audio" },
                { "BalloonBothTitle", "EAS – Salida y entrada cambiadas" },
                { "ListOutputs", "Salidas de audio activas" },
                { "ListInputs", "Entradas de audio activas" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Mayús" },
                { "ModWin", "Win" },
                { "KeySpace", "Espacio" },
                { "KeyDelete", "Supr" },
                { "KeyInsert", "Ins" },
                { "KeyHome", "Inicio" },
                { "KeyEnd", "Fin" },
                { "KeyPgUp", "RePág" },
                { "KeyPgDn", "AvPág" }
            };

            all["it"] = new Dictionary<string, string>
            {
                { "OutputSection", "USCITA AUDIO" },
                { "InputSection", "INGRESSO AUDIO" },
                { "SwitchBtn", "Cambia" },
                { "ClearBtn", "Cancella" },
                { "RefreshBtn", "Aggiorna" },
                { "HotkeyLabel", "Scorciatoia:" },
                { "HotkeyNotSet", "Non impostata" },
                { "HotkeyPress", "Premi una combinazione..." },
                { "HotkeyInUse", "Impossibile registrare la scorciatoia (già in uso?)." },
                { "HotkeyDuplicate", "Stessa scorciatoia dell'uscita audio." },
                { "SyncCheck", "Cambia ingresso e uscita insieme" },
                { "SyncHint", "Cambiato con la scorciatoia dell'uscita audio." },
                { "SyncHelpTitle", "Cambia ingresso e uscita insieme" },
                { "SyncHelpBody", "Se NON selezionato:\nUscita e ingresso audio vengono cambiati separatamente con le rispettive scorciatoie.\n\nSe SELEZIONATO:\nLa scorciatoia dell'uscita audio cambia sia l'uscita CHE l'ingresso contemporaneamente. La scorciatoia separata per l'ingresso è disabilitata." },
                { "StartWithWindows", "Avvia con Windows" },
                { "CloseToTray", "Chiudi nell'area di notifica" },
                { "LanguageLabel", "Lingua:" },
                { "Ready", "Pronto" },
                { "Refreshed", "Elenco dispositivi aggiornato." },
                { "OutHkSaved", "Scorciatoia uscita audio salvata." },
                { "InHkSaved", "Scorciatoia ingresso audio salvata." },
                { "StartupOn", "Avvio con Windows attivato." },
                { "StartupOff", "Avvio con Windows disattivato." },
                { "StartupError", "Impossibile modificare l'avvio automatico." },
                { "TrayOn", "Alla chiusura EAS viene ridotto nell'area di notifica." },
                { "TrayOff", "Alla chiusura EAS viene terminato." },
                { "NoOutput", "Nessuna uscita attiva" },
                { "NoInput", "Nessun ingresso attivo" },
                { "NoOutputsError", "Nessuna uscita audio attiva trovata." },
                { "NoInputsError", "Nessun ingresso audio attivo trovato." },
                { "UnknownDevice", "Dispositivo sconosciuto" },
                { "DevicesZero", "(0 dispositivi)" },
                { "StatusOutput", "Uscita: " },
                { "StatusInput", "Ingresso: " },
                { "Error", "Errore" },
                { "TrayOpen", "Apri EAS" },
                { "TraySwitchOut", "Cambia uscita audio" },
                { "TraySwitchIn", "Cambia ingresso audio" },
                { "TrayExit", "Esci" },
                { "BalloonOutTitle", "EAS – Uscita audio" },
                { "BalloonInTitle", "EAS – Ingresso audio" },
                { "BalloonBothTitle", "EAS – Uscita e ingresso cambiati" },
                { "ListOutputs", "Uscite audio attive" },
                { "ListInputs", "Ingressi audio attivi" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Maiusc" },
                { "ModWin", "Win" },
                { "KeySpace", "Spazio" },
                { "KeyDelete", "Canc" },
                { "KeyInsert", "Ins" },
                { "KeyHome", "Home" },
                { "KeyEnd", "Fine" },
                { "KeyPgUp", "PagSu" },
                { "KeyPgDn", "PagGiù" }
            };

            all["pt"] = new Dictionary<string, string>
            {
                { "OutputSection", "SAÍDA DE ÁUDIO" },
                { "InputSection", "ENTRADA DE ÁUDIO" },
                { "SwitchBtn", "Alternar" },
                { "ClearBtn", "Limpar" },
                { "RefreshBtn", "Atualizar" },
                { "HotkeyLabel", "Atalho:" },
                { "HotkeyNotSet", "Não definido" },
                { "HotkeyPress", "Pressione uma combinação..." },
                { "HotkeyInUse", "Não foi possível registrar o atalho (em uso?)." },
                { "HotkeyDuplicate", "Mesmo atalho da saída de áudio." },
                { "SyncCheck", "Alternar entrada e saída juntas" },
                { "SyncHint", "Alternado junto com o atalho de saída." },
                { "SyncHelpTitle", "Alternar entrada e saída juntas" },
                { "SyncHelpBody", "Quando DESMARCADO:\nSaída e entrada de áudio são alternadas separadamente com seus próprios atalhos.\n\nQuando MARCADO:\nO atalho da saída de áudio alterna saída E entrada ao mesmo tempo. O atalho separado da entrada fica desativado." },
                { "StartWithWindows", "Iniciar com o Windows" },
                { "CloseToTray", "Fechar para a bandeja" },
                { "LanguageLabel", "Idioma:" },
                { "Ready", "Pronto" },
                { "Refreshed", "Lista de dispositivos atualizada." },
                { "OutHkSaved", "Atalho da saída de áudio salvo." },
                { "InHkSaved", "Atalho da entrada de áudio salvo." },
                { "StartupOn", "Inicialização com o Windows ativada." },
                { "StartupOff", "Inicialização com o Windows desativada." },
                { "StartupError", "Não foi possível alterar a inicialização." },
                { "TrayOn", "Ao fechar, o EAS será minimizado para a bandeja." },
                { "TrayOff", "Ao fechar, o EAS será encerrado." },
                { "NoOutput", "Nenhuma saída ativa" },
                { "NoInput", "Nenhuma entrada ativa" },
                { "NoOutputsError", "Nenhuma saída de áudio ativa encontrada." },
                { "NoInputsError", "Nenhuma entrada de áudio ativa encontrada." },
                { "UnknownDevice", "Dispositivo desconhecido" },
                { "DevicesZero", "(0 dispositivos)" },
                { "StatusOutput", "Saída: " },
                { "StatusInput", "Entrada: " },
                { "Error", "Erro" },
                { "TrayOpen", "Abrir EAS" },
                { "TraySwitchOut", "Alternar saída de áudio" },
                { "TraySwitchIn", "Alternar entrada de áudio" },
                { "TrayExit", "Sair" },
                { "BalloonOutTitle", "EAS – Saída de áudio" },
                { "BalloonInTitle", "EAS – Entrada de áudio" },
                { "BalloonBothTitle", "EAS – Saída e entrada alternadas" },
                { "ListOutputs", "Saídas de áudio ativas" },
                { "ListInputs", "Entradas de áudio ativas" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Shift" },
                { "ModWin", "Win" },
                { "KeySpace", "Espaço" },
                { "KeyDelete", "Del" },
                { "KeyInsert", "Ins" },
                { "KeyHome", "Home" },
                { "KeyEnd", "End" },
                { "KeyPgUp", "PgUp" },
                { "KeyPgDn", "PgDn" }
            };

            all["pl"] = new Dictionary<string, string>
            {
                { "OutputSection", "WYJŚCIE AUDIO" },
                { "InputSection", "WEJŚCIE AUDIO" },
                { "SwitchBtn", "Przełącz" },
                { "ClearBtn", "Wyczyść" },
                { "RefreshBtn", "Odśwież" },
                { "HotkeyLabel", "Skrót:" },
                { "HotkeyNotSet", "Nie ustawiono" },
                { "HotkeyPress", "Naciśnij kombinację klawiszy..." },
                { "HotkeyInUse", "Nie udało się zarejestrować skrótu (zajęty?)." },
                { "HotkeyDuplicate", "Taki sam skrót jak dla wyjścia audio." },
                { "SyncCheck", "Przełączaj wejście i wyjście razem" },
                { "SyncHint", "Przełączane razem ze skrótem wyjścia audio." },
                { "SyncHelpTitle", "Przełączaj wejście i wyjście razem" },
                { "SyncHelpBody", "Gdy ODZNACZONE:\nWyjście i wejście audio przełączane są osobno swoimi skrótami.\n\nGdy ZAZNACZONE:\nSkrót wyjścia audio przełącza jednocześnie wyjście ORAZ wejście. Osobny skrót wejścia jest wtedy wyłączony." },
                { "StartWithWindows", "Uruchamiaj z systemem Windows" },
                { "CloseToTray", "Zamknij do zasobnika" },
                { "LanguageLabel", "Język:" },
                { "Ready", "Gotowy" },
                { "Refreshed", "Lista urządzeń odświeżona." },
                { "OutHkSaved", "Zapisano skrót wyjścia audio." },
                { "InHkSaved", "Zapisano skrót wejścia audio." },
                { "StartupOn", "Autostart z Windows włączony." },
                { "StartupOff", "Autostart z Windows wyłączony." },
                { "StartupError", "Nie udało się zmienić autostartu." },
                { "TrayOn", "Zamknięcie minimalizuje EAS do zasobnika." },
                { "TrayOff", "Zamknięcie kończy działanie EAS." },
                { "NoOutput", "Brak aktywnego wyjścia" },
                { "NoInput", "Brak aktywnego wejścia" },
                { "NoOutputsError", "Nie znaleziono aktywnych wyjść audio." },
                { "NoInputsError", "Nie znaleziono aktywnych wejść audio." },
                { "UnknownDevice", "Nieznane urządzenie" },
                { "DevicesZero", "(0 urządzeń)" },
                { "StatusOutput", "Wyjście: " },
                { "StatusInput", "Wejście: " },
                { "Error", "Błąd" },
                { "TrayOpen", "Otwórz EAS" },
                { "TraySwitchOut", "Przełącz wyjście audio" },
                { "TraySwitchIn", "Przełącz wejście audio" },
                { "TrayExit", "Zakończ" },
                { "BalloonOutTitle", "EAS – Wyjście audio" },
                { "BalloonInTitle", "EAS – Wejście audio" },
                { "BalloonBothTitle", "EAS – Przełączono wyjście i wejście" },
                { "ListOutputs", "Aktywne wyjścia audio" },
                { "ListInputs", "Aktywne wejścia audio" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Shift" },
                { "ModWin", "Win" },
                { "KeySpace", "Spacja" },
                { "KeyDelete", "Del" },
                { "KeyInsert", "Ins" },
                { "KeyHome", "Home" },
                { "KeyEnd", "End" },
                { "KeyPgUp", "PgUp" },
                { "KeyPgDn", "PgDn" }
            };

            all["nl"] = new Dictionary<string, string>
            {
                { "OutputSection", "AUDIO-UITGANG" },
                { "InputSection", "AUDIO-INGANG" },
                { "SwitchBtn", "Wisselen" },
                { "ClearBtn", "Wissen" },
                { "RefreshBtn", "Vernieuwen" },
                { "HotkeyLabel", "Sneltoets:" },
                { "HotkeyNotSet", "Niet ingesteld" },
                { "HotkeyPress", "Druk een toetscombinatie..." },
                { "HotkeyInUse", "Sneltoets kon niet worden geregistreerd (al in gebruik?)." },
                { "HotkeyDuplicate", "Zelfde sneltoets als audio-uitgang." },
                { "SyncCheck", "Ingang en uitgang tegelijk wisselen" },
                { "SyncHint", "Wordt meewisseld met de uitgangssneltoets." },
                { "SyncHelpTitle", "Ingang en uitgang tegelijk wisselen" },
                { "SyncHelpBody", "Wanneer UITGEVINKT:\nAudio-uitgang en -ingang worden apart gewisseld met hun eigen sneltoets.\n\nWanneer AANGEVINKT:\nDe sneltoets voor de audio-uitgang wisselt zowel de uitgang ALS de ingang tegelijk. De aparte ingangssneltoets wordt uitgeschakeld." },
                { "StartWithWindows", "Starten met Windows" },
                { "CloseToTray", "Sluiten naar systeemvak" },
                { "LanguageLabel", "Taal:" },
                { "Ready", "Gereed" },
                { "Refreshed", "Apparatenlijst vernieuwd." },
                { "OutHkSaved", "Sneltoets voor audio-uitgang opgeslagen." },
                { "InHkSaved", "Sneltoets voor audio-ingang opgeslagen." },
                { "StartupOn", "Starten met Windows ingeschakeld." },
                { "StartupOff", "Starten met Windows uitgeschakeld." },
                { "StartupError", "Opstartinstelling kon niet worden gewijzigd." },
                { "TrayOn", "Sluiten minimaliseert EAS naar het systeemvak." },
                { "TrayOff", "Sluiten beëindigt EAS volledig." },
                { "NoOutput", "Geen actieve uitgang" },
                { "NoInput", "Geen actieve ingang" },
                { "NoOutputsError", "Geen actieve audio-uitgangen gevonden." },
                { "NoInputsError", "Geen actieve audio-ingangen gevonden." },
                { "UnknownDevice", "Onbekend apparaat" },
                { "DevicesZero", "(0 apparaten)" },
                { "StatusOutput", "Uitgang: " },
                { "StatusInput", "Ingang: " },
                { "Error", "Fout" },
                { "TrayOpen", "EAS openen" },
                { "TraySwitchOut", "Audio-uitgang wisselen" },
                { "TraySwitchIn", "Audio-ingang wisselen" },
                { "TrayExit", "Afsluiten" },
                { "BalloonOutTitle", "EAS – Audio-uitgang" },
                { "BalloonInTitle", "EAS – Audio-ingang" },
                { "BalloonBothTitle", "EAS – Uitgang & ingang gewisseld" },
                { "ListOutputs", "Actieve audio-uitgangen" },
                { "ListInputs", "Actieve audio-ingangen" },
                { "ModCtrl", "Ctrl" },
                { "ModAlt", "Alt" },
                { "ModShift", "Shift" },
                { "ModWin", "Win" },
                { "KeySpace", "Spatie" },
                { "KeyDelete", "Del" },
                { "KeyInsert", "Ins" },
                { "KeyHome", "Home" },
                { "KeyEnd", "End" },
                { "KeyPgUp", "PgUp" },
                { "KeyPgDn", "PgDn" }
            };

            return all;
        }
    }
}
