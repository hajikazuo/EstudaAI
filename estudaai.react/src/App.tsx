import { useState, type FormEvent } from 'react'
import { getPerguntas } from './services/iaService'
import type { OllamaQuestionDto } from './types/ollama'
import './App.css'

function App() {
    const [vestibular, setVestibular] = useState('')
    const [tema, setTema] = useState('')
    const [perguntas, setPerguntas] = useState<OllamaQuestionDto[]>([])
    const [loading, setLoading] = useState(false)
    const [error, setError] = useState('')

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        if (loading || !vestibular.trim() || !tema.trim()) return

        setLoading(true)
        setError('')
        setPerguntas([])

        try {
            const data = await getPerguntas({
                vestibular: vestibular.trim(),
                tema: tema.trim(),
            })
            setPerguntas(data.perguntas)
        } catch (error) {
            setError(error instanceof Error ? error.message : 'Não foi possível gerar as perguntas.')
        } finally {
            setLoading(false)
        }
    }

    return (
        <main id="center">
            <h1>EstudaAI</h1>
            <form onSubmit={handleSubmit}>
                <p>
                    <label htmlFor="vestibular">Vestibular</label><br />
                    <input id="vestibular" value={vestibular} onChange={(e) => setVestibular(e.target.value)} required />
                </p>
                <p>
                    <label htmlFor="tema">Tema</label><br />
                    <input id="tema" value={tema} onChange={(e) => setTema(e.target.value)} required />
                </p>
                <button className="counter" type="submit" disabled={loading}>
                    {loading ? 'Gerando perguntas...' : 'Gerar perguntas'}
                </button>
            </form>
            {loading && <p role="status">Aguarde a resposta da IA.</p>}
            {error && <p role="alert">{error}</p>}
            <ol aria-label="Perguntas geradas">
                {perguntas.map((pergunta, index) => (
                    <li key={index}>
                        <p>{pergunta.enunciado}</p>
                        <ol type="A">
                            {pergunta.alternativas.map((alternativa, i) => <li key={i}>{alternativa}</li>)}
                        </ol>
                    </li>
                ))}
            </ol>
        </main>
    )
}

export default App
