import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createMemoryHistory, createRouter } from 'vue-router'
import App from '../App.vue'
import appRouter from '../router'

async function mountRecipeList() {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: appRouter.options.routes,
  })
  await router.push('/')
  await router.isReady()
  const wrapper = mount(App, { global: { plugins: [router] } })
  await flushPromises()
  return wrapper
}

afterEach(() => {
  vi.unstubAllGlobals()
})

describe('Recipe search', () => {
  it('sends filters on submit and removes them when cleared', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: async () => [{ id: 1, title: 'Tomato pasta', description: null, servings: 2, minutes: 20 }],
    })
    vi.stubGlobal('fetch', fetchMock)
    const wrapper = await mountRecipeList()
    expect(fetchMock.mock.calls[0]?.[0]).toBe('/api/recipes')
    expect(wrapper.get('h1').text()).toBe('Recipes')
    expect(wrapper.text()).toContain('Tomato pasta')

    await wrapper.get('#recipe-search').setValue(' tomato ')
    await wrapper.get('#max-minutes').setValue('30')
    await wrapper.get('form').trigger('submit')
    await flushPromises()
    expect(fetchMock.mock.calls[1]?.[0]).toBe('/api/recipes?search=tomato&maxMinutes=30')

    await wrapper.get('button[type="button"]').trigger('click')
    await flushPromises()
    expect(fetchMock.mock.calls[2]?.[0]).toBe('/api/recipes')
    wrapper.unmount()
  })

  it('shows an error when loading fails', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('Network error')))
    const wrapper = await mountRecipeList()
    expect(wrapper.get('[role="alert"]').text()).toContain('Could not load recipes')
    wrapper.unmount()
  })
})
