using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;

var ml = new MLContext(seed: 1);

IDataView data = ml.Data.LoadFromTextFile<BookRating>(
    "book-ratings.csv", hasHeader: true, separatorChar: ',');

var split = ml.Data.TrainTestSplit(data, testFraction: 0.2);

var options = new MatrixFactorizationTrainer.Options
{
    MatrixColumnIndexColumnName = "UserKey",
    MatrixRowIndexColumnName = "BookKey",
    LabelColumnName = "Label",
    NumberOfIterations = 20,
    ApproximationRank = 4
};

var pipeline = ml.Transforms.Conversion.MapValueToKey("UserKey", "UserId")
    .Append(ml.Transforms.Conversion.MapValueToKey("BookKey", "BookId"))
    .Append(ml.Recommendation().Trainers.MatrixFactorization(options));

var trainRows = ml.Data
    .CreateEnumerable<BookRating>(
        split.TrainSet, reuseRowObject: false)
    .ToList();

var random = new Random(1);
trainRows = trainRows.OrderBy(x => random.Next()).ToList();

var configurations = new[]
{
    (Name: "C1", Fraction: 1.0),
    (Name: "C2", Fraction: 0.25),
    (Name: "C3", Fraction: 0.50)
};
var smallestSubset = trainRows
    .Take((int)(trainRows.Count * 0.25))
    .ToList();

var knownUsers = smallestSubset
    .Select(x => x.UserId).ToHashSet();

var knownBooks = smallestSubset
    .Select(x => x.BookId).ToHashSet();

var commonTestRows = ml.Data
    .CreateEnumerable<BookRating>(
        split.TestSet, reuseRowObject: false)
    .Where(x => knownUsers.Contains(x.UserId)
             && knownBooks.Contains(x.BookId))
    .ToList();

var commonTestData = ml.Data
    .LoadFromEnumerable(commonTestRows);
foreach (var config in configurations)
{
    int count = (int)(trainRows.Count * config.Fraction);

    var subset = trainRows.Take(count).ToList();

    IDataView trainData = ml.Data.LoadFromEnumerable(subset);

    ITransformer model = pipeline.Fit(trainData);

    var predictions = model.Transform(commonTestData);

    var scores = ml.Data
        .CreateEnumerable<BookRatingPrediction>(
            predictions, reuseRowObject: false)
        .ToList();

    Console.WriteLine($"Evaluari test = {scores.Count}");
    Console.WriteLine($"Predictii valide = {scores.Count(s => float.IsFinite(s.Score))}");

    var m = ml.Regression.Evaluate(predictions);

    Console.WriteLine(
        $"{config.Name}: Evaluari = {count}, RMSE = {m.RootMeanSquaredError:0.0000}");
}

public class BookRating
{
    [LoadColumn(0)]
    public float UserId { get; set; }

    [LoadColumn(1)]
    public float BookId { get; set; }

    [LoadColumn(2), ColumnName("Label")]
    public float Rating { get; set; }
}

public class BookRatingPrediction
{
    public float Score { get; set; }
}