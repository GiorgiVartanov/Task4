import {
  DEFAULT_MOVE_TITLES,
  MOVE_TITLE_MAX_LENGTH,
  MINIMUM_MOVE_COUNT,
} from "../constants/game-constants.js"
import { addMoves } from "../api/add-moves.js"
import { gameState } from "../state/game-state.js"
import { domElements } from "./dom-elements.js"
import { prepareRound, renderMoveButtons, renderScores } from "./game-board.js"
import { clearHelperChat } from "./helper-chat.js"

const getMoveListError = () => {
  if (gameState.moveTitles.length < MINIMUM_MOVE_COUNT) return `Keep at least ${MINIMUM_MOVE_COUNT} moves.`

  if (gameState.moveTitles.length % 2 === 0) return "The number of moves must be odd. Delete or add a move before closing settings."

  if (gameState.moveTitles.some((title) => !title.trim())) return "Move titles cannot be empty."

  if (
    new Set(gameState.moveTitles.map((title) => title.trim().toLocaleLowerCase())).size !==
    gameState.moveTitles.length
  )
    return "Every move must have a unique name."

  return null
}

const showSettingsError = (message) => {
  domElements.settingsCloseError.textContent = message
  domElements.settingsCloseError.classList.remove("hidden")
}

const clearSettingsError = () => {
  domElements.settingsCloseError.textContent = ""
  domElements.settingsCloseError.classList.add("hidden")
}

const wiggleSettingsDialog = () => {
  domElements.settingsModalPanel.classList.remove("modal-wiggle")
  void domElements.settingsModalPanel.offsetWidth
  domElements.settingsModalPanel.classList.add("modal-wiggle")
}

const getDropPosition = (clientY) => {
  const draggedRow = domElements.settingsMoveList.querySelector(".settings-move-row.is-dragging")
  const rows = [...domElements.settingsMoveList.querySelectorAll(".settings-move-row")].filter(
    (row) => row !== draggedRow,
  )

  if (!rows.length) return null

  for (const row of rows) {
    const rect = row.getBoundingClientRect()

    if (clientY < rect.top + rect.height / 2) return { index: Number(row.dataset.moveIndex), row, side: "before" }
  }

  const lastRow = rows.at(-1)

  return { index: Number(lastRow.dataset.moveIndex) + 1, row: lastRow, side: "after" }
}

const renderSettingsList = () => {
  domElements.settingsMoveList.replaceChildren()
  const searchText = domElements.moveSearchInput.value.trim().toLowerCase()

  gameState.moveTitles.forEach((moveTitle, moveIndex) => {
    if (searchText && !moveTitle.toLowerCase().includes(searchText)) return

    const listItem = document.createElement("li")
    listItem.className =
      "settings-move-row grid grid-cols-[2.5rem_minmax(0,1fr)_auto] items-center gap-2 rounded-box bg-base-200 p-3"
    listItem.dataset.moveIndex = String(moveIndex)

    const dragHandle = document.createElement("button")
    dragHandle.type = "button"
    dragHandle.className = "move-drag-handle btn btn-ghost btn-sm cursor-grab px-1"
    dragHandle.draggable = true
    dragHandle.setAttribute("aria-label", `Drag ${moveTitle} to reorder`)
    dragHandle.innerHTML = '<span class="icon-[lucide--grip-vertical] text-lg"></span>'
    dragHandle.addEventListener("dragstart", (event) => {
      event.dataTransfer.effectAllowed = "move"
      event.dataTransfer.setData("text/plain", String(moveIndex))
      listItem.classList.add("is-dragging")
    })
    dragHandle.addEventListener("dragend", () => {
      listItem.classList.remove("is-dragging")
      renderSettingsList()
    })

    const input = document.createElement("input")
    input.className = "input input-bordered input-sm w-full"
    input.maxLength = MOVE_TITLE_MAX_LENGTH
    input.value = moveTitle
    input.addEventListener("change", () => {
      const trimmedTitle = input.value.trim()

      if (!trimmedTitle) {
        input.value = moveTitle
        showSettingsError("Move titles cannot be empty.")

        return
      }

      const duplicate = gameState.moveTitles.some(
        (title, index) =>
          index !== moveIndex && title.trim().toLowerCase() === trimmedTitle.toLowerCase(),
      )

      if (duplicate) {
        input.value = moveTitle
        showSettingsError("Every move must have a unique name.")

        return
      }

      gameState.moveTitles[moveIndex] = trimmedTitle
      clearSettingsError()
      renderMoveButtons()
      renderSettingsList()
    })

    const textColumn = document.createElement("div")
    textColumn.className = "min-w-0"
    const label = document.createElement("div")
    label.className = "mt-1 truncate text-xs opacity-60"

    const beatenTitles = Array.from(
      { length: Math.floor((gameState.moveTitles.length - 1) / 2) },
      (_, distance) =>
        gameState.moveTitles[
          (moveIndex - distance - 1 + gameState.moveTitles.length) % gameState.moveTitles.length
        ],
    )
    label.textContent = `beats: ${beatenTitles.join(", ")}`
    textColumn.append(input, label)

    const removeButton = document.createElement("button")
    removeButton.type = "button"
    removeButton.className = "settings-remove-button btn btn-ghost btn-sm px-2 text-error"
    removeButton.disabled = gameState.moveTitles.length <= MINIMUM_MOVE_COUNT
    removeButton.innerHTML = '<span class="icon-[lucide--x] text-lg"></span>'
    removeButton.addEventListener("click", () => {
      gameState.moveTitles.splice(moveIndex, 1)
      renderMoveButtons()
      const validationError = getMoveListError()

      if (validationError) showSettingsError(validationError)
      else clearSettingsError()

      renderSettingsList()
    })

    listItem.append(dragHandle, textColumn, removeButton)
    domElements.settingsMoveList.appendChild(listItem)
  })
}

const closeSettingsDialog = async () => {
  const validationError = getMoveListError()

  if (validationError) {
    showSettingsError(validationError)
    wiggleSettingsDialog()

    return
  }

  clearSettingsError()
  domElements.settingsDialog.close()
  await prepareRound()
}

export const initializeSettingsDialog = () => {
  domElements.settingsMoveList.addEventListener("dragover", (event) => {
    if (!event.dataTransfer.types.includes("text/plain")) return

    event.preventDefault()
    const position = getDropPosition(event.clientY)
    const draggedRow = domElements.settingsMoveList.querySelector(".settings-move-row.is-dragging")

    if (!position || !draggedRow) return

    const insertionPoint = position.side === "before" ? position.row : position.row.nextSibling

    if (draggedRow !== insertionPoint && draggedRow.nextSibling !== insertionPoint)
      domElements.settingsMoveList.insertBefore(draggedRow, insertionPoint)
  })

  domElements.settingsMoveList.addEventListener("drop", (event) => {
    if (!event.dataTransfer.types.includes("text/plain")) return

    event.preventDefault()
    const oldMoveIndex = Number(event.dataTransfer.getData("text/plain"))
    const position = getDropPosition(event.clientY)

    if (!position || !Number.isInteger(oldMoveIndex)) return

    const movedTitle = gameState.moveTitles.splice(oldMoveIndex, 1)[0]
    let insertionIndex = position.index

    if (oldMoveIndex < insertionIndex) insertionIndex--

    gameState.moveTitles.splice(insertionIndex, 0, movedTitle)
    renderMoveButtons()
    renderSettingsList()
  })

  domElements.openSettingsButton.addEventListener("click", async () => {
    renderSettingsList()
    domElements.settingsDialog.showModal()
  })

  domElements.addMovesButton.addEventListener("click", async () => {
    try {
      gameState.moveTitles = (await addMoves(gameState.moveTitles)).moveTitles
      renderMoveButtons()
      const validationError = getMoveListError()

      if (validationError) showSettingsError(validationError)
      else clearSettingsError()

      renderSettingsList()
    } catch (error) {
      showSettingsError(error.message)
    }
  })

  domElements.closeSettingsButton.addEventListener("click", closeSettingsDialog)
  domElements.resetMovesButton.addEventListener("click", () => {
    gameState.moveTitles = [...DEFAULT_MOVE_TITLES]
    gameState.playerScore = 0
    gameState.computerScore = 0
    gameState.recentRounds = []
    clearHelperChat()
    renderMoveButtons()
    renderScores()
    clearSettingsError()
    renderSettingsList()
  })
  domElements.moveSearchInput.addEventListener("input", renderSettingsList)
  domElements.settingsDialog.addEventListener("cancel", (event) => {
    event.preventDefault()
    closeSettingsDialog()
  })
  domElements.settingsDialog.addEventListener("click", (event) => {
    if (event.target === domElements.settingsDialog) closeSettingsDialog()
  })
}
