using Google.Protobuf;
using Grpc.Core;
using Microsoft.ML;
using Microsoft.ML.Data;
using MovieRecommenderGrpcService;
using MovieRecommenderGrpcService.Models;
namespace MovieRecommenderGrpcService;
using Microsoft.Extensions.Hosting;
using System.IO;

public class MovieRecommenderService :
MovieRecommender.MovieRecommenderBase
{
    private readonly PredictionEngine<MovieRatingData,
   MovieRatingPrediction> _predictionEngine;
    public MovieRecommenderService(IHostEnvironment env)
    {
        var mlContext = new MLContext();
        string mlModelPath = Path.Combine(env.ContentRootPath, "MLModels", "MovieRecommenderModel.mlnet");
        ITransformer mlModel = mlContext.Model.Load(mlModelPath, out _);

        _predictionEngine = mlContext.Model.CreatePredictionEngine<MovieRatingData, MovieRatingPrediction>(mlModel);
    }
    public override Task<RecommendationReply>
   Recommend(RecommendationRequest request, ServerCallContext context)
    {
        var input = new MovieRatingData
        {
            userId = request.UserId,
            movieId = request.MovieId
        };
        var prediction = _predictionEngine.Predict(input);
        var score = float.IsNaN(prediction.Score) ? 0 :
            prediction.Score;
        string message = score >= 3.5f ? "Highly recommended"
                : score >= 2.5f ? "Neutral"
                : "Not recommended";

        var reply = new RecommendationReply
        {
            Score = score,
            Recommended = score >= 3.5f,
            Message = message
        };
        return Task.FromResult(reply);
    }
}