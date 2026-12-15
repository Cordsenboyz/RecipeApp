<script setup lang="ts">
import { onMounted, ref } from 'vue'

interface RecipeSummary {
  id: number
  title: string
  description: string | null
  servings: number
  minutes: number
}

const recipes = ref<RecipeSummary[]>([])
const error = ref('')
const loading = ref(true)

onMounted(async () => {
  try {
    const response = await fetch('/api/recipes')
    if (!response.ok) throw new Error('Could not load recipes')
    recipes.value = await response.json()
  } catch {
    error.value = 'Could not load recipes.'
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <main>
    <h1>Recipes</h1>
    <p v-if="loading">Loading recipes…</p>
    <p v-else-if="error" role="alert">{{ error }}</p>
    <p v-else-if="!recipes.length">No recipes yet.</p>
    <ul v-else>
      <li v-for="recipe in recipes" :key="recipe.id">
        <RouterLink :to="{ name: 'recipe-detail', params: { id: recipe.id } }">
          {{ recipe.title }}
        </RouterLink>
        ({{ recipe.minutes }} min)
      </li>
    </ul>
  </main>
</template>
