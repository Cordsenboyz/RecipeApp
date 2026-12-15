<script setup lang="ts">
import { ref, watch } from 'vue'

interface RecipeDetail {
  id: number
  title: string
  description: string | null
  servings: number
  minutes: number
  ingredients: { name: string; amount: number | null; unit: string | null }[]
  steps: { position: number; text: string }[]
}

const props = defineProps<{ id: string }>()
const recipe = ref<RecipeDetail | null>(null)
const error = ref('')
const loading = ref(true)

watch(() => props.id, async (id, _, onCleanup) => {
  const controller = new AbortController()
  onCleanup(() => controller.abort())
  recipe.value = null
  error.value = ''
  loading.value = true
  try {
    const response = await fetch(`/api/recipes/${encodeURIComponent(id)}`, { signal: controller.signal })
    if (response.status === 404) {
      error.value = 'Recipe not found.'
      return
    }
    if (!response.ok) throw new Error('Could not load recipe')
    recipe.value = await response.json()
  } catch {
    if (!controller.signal.aborted) error.value = 'Could not load recipe.'
  } finally {
    if (!controller.signal.aborted) loading.value = false
  }
}, { immediate: true })
</script>

<template>
  <main>
    <RouterLink :to="{ name: 'recipes' }">Back to recipes</RouterLink>
    <p v-if="loading">Loading recipe…</p>
    <p v-else-if="error" role="alert">{{ error }}</p>
    <article v-else-if="recipe">
      <h1>{{ recipe.title }}</h1>
      <p v-if="recipe.description">{{ recipe.description }}</p>
      <p>{{ recipe.servings }} servings · {{ recipe.minutes }} min</p>
      <h2>Ingredients</h2>
      <p v-if="!recipe.ingredients.length">No ingredients added yet.</p>
      <ul v-else>
        <li v-for="(ingredient, index) in recipe.ingredients" :key="index">
          {{ ingredient.amount ?? '' }} {{ ingredient.unit ?? '' }} {{ ingredient.name }}
        </li>
      </ul>
      <h2>Steps</h2>
      <p v-if="!recipe.steps.length">No steps added yet.</p>
      <ol v-else>
        <li v-for="(step, index) in recipe.steps" :key="index">{{ step.text }}</li>
      </ol>
    </article>
  </main>
</template>
