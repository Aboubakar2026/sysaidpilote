"use client";

import { useState } from 'react';
import GeneratorForm from '../components/GeneratorForm';
import ResultDisplay from '../components/ResultDisplay';

export default function Home() {
  const [generatedContent, setGeneratedContent] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  const handleGenerate = async (prompt: string) => {
    setIsLoading(true);
    setGeneratedContent(''); // Clear previous content

    try {
      const response = await fetch('/api/generate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ prompt }),
      });

      if (!response.ok) {
        throw new Error('Failed to generate content');
      }

      const data = await response.json();
      setGeneratedContent(data.content);
    } catch (error) {
      console.error('Generation Error:', error);
      setGeneratedContent('<p style="color: red;">Une erreur est survenue lors de la génération du contenu.</p>');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <main className="flex flex-col items-center justify-center min-h-screen p-8 bg-gray-50">
      <div className="w-full max-w-4xl text-center">
        <h1 className="text-4xl font-bold text-gray-800">Générateur de Contenu IA</h1>
        <p className="mt-2 text-lg text-gray-600">
          Créez des landing pages et des emails optimisés en quelques secondes.
        </p>
      </div>

      <div className="w-full max-w-lg mt-8">
        <GeneratorForm onSubmit={handleGenerate} isLoading={isLoading} />
      </div>

      <ResultDisplay content={generatedContent} />
    </main>
  );
}