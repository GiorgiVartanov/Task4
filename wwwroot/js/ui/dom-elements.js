import { ELEMENT_IDS } from "../constants/element-ids.js"

export const domElements = Object.fromEntries(
  Object.entries(ELEMENT_IDS).map(([key, id]) => [key, document.getElementById(id)]),
)