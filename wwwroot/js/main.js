import { renderMoveButtons, renderScores, prepareRound } from "./ui/game-board.js"
import { initializeSettingsDialog } from "./ui/settings-dialog.js"
import { initializeHelperChat } from "./ui/helper-chat.js"

renderMoveButtons()
renderScores()
initializeSettingsDialog()
initializeHelperChat()
prepareRound()