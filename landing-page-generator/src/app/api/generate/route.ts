import { NextResponse } from 'next/server';

export async function POST(request: Request) {
  try {
    const { prompt } = await request.json();

    if (!prompt) {
      return NextResponse.json({ error: 'Prompt is required' }, { status: 400 });
    }

    // Simulate a delay to mimic a real AI model's response time
    await new Promise(resolve => setTimeout(resolve, 1500));

    // Simulate the AI-generated content
    const generatedHtml = `
      <div style="font-family: sans-serif; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;">
        <h1 style="font-size: 2em; color: #1e293b;">Votre Contenu Généré par l'IA</h1>
        <p style="margin-top: 10px; color: #475569;">Ceci est une réponse simulée pour la demande : "<strong>${prompt}</strong>".</p>
        <p style="margin-top: 20px;">Dans une version future, ce contenu sera généré par un véritable modèle de langage pour créer des landing pages et des emails uniques et optimisés.</p>
        <a href="#" style="display: inline-block; margin-top: 20px; padding: 12px 24px; background-color: #4f46e5; color: white; text-decoration: none; border-radius: 5px; font-weight: bold;">
          Appel à l'action
        </a>
      </div>
    `;

    return NextResponse.json({ content: generatedHtml });
  } catch (error) {
    console.error('API /api/generate Error:', error);
    return NextResponse.json({ error: 'An unexpected error occurred.' }, { status: 500 });
  }
}